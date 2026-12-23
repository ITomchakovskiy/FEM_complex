using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using MKE_complex.DofsEnumerators;
using MKE_complex.FiniteElements;
using MKE_complex.Matrix;
using MKE_complex.Matrix.SLAESolvers;
using MKE_complex.Mesh;
using MKE_complex.Problems.Materials;
using MKE_complex.Problems.Materials.MaterialsClasses.Elliptic.Scalar;
using MKE_complex.Problems.Materials.MaterialsClasses.Elliptic.Scalar.Parabolic;
using MKE_complex.Vector;

namespace MKE_complex.Problems;

public class ScalarPorabolicProblem<VectorT> where VectorT : VectorBase<double, VectorT>
{
    public IFiniteElementMesh<VectorT>? Mesh { get; set; }

    private Dictionary<string, IMaterial<VectorT>> Materials;
    public double[]? Solution { get; set; }

    private (double[][] M, double[][] MSigma, double[][] G) calcLocalMassAndStiffnessMatrix(IFiniteElementScalarEllipticProblemCalculation<VectorT> element, SolidMaterialForScalarParabolicProblem<VectorT> material, ReadOnlySpan<VectorT> vertices, double t)
    {
        Func<VectorT, double> gammaFunc = vector => material.Gamma(vector, t);
        Func<VectorT, double> lambdaFunc = vector => material.Lambda(vector, t);
        //double sigma = vertices.ToArray().Average(v => material.Sigma(v, t));
        var M = element.CalcLocalMassMatrix(vertices, gammaFunc);
        var MSigma = element.CalcLocalMassMatrix(vertices, vec => material.Sigma(vec,t));
        var G = element.CalcLocalStiffnessMatrix(vertices, lambdaFunc);
        return (M,MSigma,G);
    }

    private double[][] calcLocalMatrix(double[][] M, double[][] MSigma, double[][] G, SolidMaterialForScalarParabolicProblem<VectorT> material, ReadOnlySpan<VectorT> vertices, (double t_2, double t_1, double t) T)
    {
        double Dt = T.t - T.t_2, Dt0 = T.t - T.t_1;
        double coef = (Dt + Dt0) / (Dt * Dt0);
        var result = G.Select((row,i) => row.Select((el,j) => el + coef * MSigma[i][j] + M[i][j] ).ToArray()).ToArray();
        return result;
    }

    private double[][] calcLocalMatrix(double[][] M, double[][] MSigma, double[][] G, SolidMaterialForScalarParabolicProblem<VectorT> material, ReadOnlySpan<VectorT> vertices, (double t_1, double t) T)
    {
        double Dt = T.t - T.t_1;
        double coef = 1d / Dt;
        var result = G.Select((row,i) => row.Select((el,j) => el + coef * MSigma[i][j] + M[i][j] ).ToArray()).ToArray();
        return result;
    }

    private double[] calcLocalRightSide(double[][] MSigma, (double[] q_2, double[] q_1) Q, IFiniteElementScalarEllipticProblemCalculation<VectorT> element, SolidMaterialForScalarParabolicProblem<VectorT> material, ReadOnlySpan<VectorT> vertices, (double t_2, double t_1, double t) T)
    {
        var b = element.CalcLocalRightPart(vertices, vec => material.F(vec,T.t));
        double Dt = T.t - T.t_2, Dt0 = T.t - T.t_1, Dt1 = T.t_1 - T.t_2;
        double coef_2 = - Dt0 / (Dt * Dt1), coef_1 = Dt / (Dt0 * Dt1);
        var comp_2 = MSigma.Select((row,i) => row.Select((el,j) => el * Q.q_2[j]).Sum()).ToArray();
        var comp_1 = MSigma.Select((row,i) => row.Select((el,j) => el * Q.q_1[j]).Sum()).ToArray();
        var result = b.Select((el, i) => el + coef_2 * comp_2[i] + coef_1 * comp_1[i]);
        return [.. result];
    }

    private double[] calcLocalRightSide(double[][] MSigma, double[] q_1, IFiniteElementScalarEllipticProblemCalculation<VectorT> element, SolidMaterialForScalarParabolicProblem<VectorT> material, ReadOnlySpan<VectorT> vertices, (double t_1, double t) T)
    {
        var b = element.CalcLocalRightPart(vertices, vec => material.F(vec,T.t));
        double Dt = T.t - T.t_1;
        double coef_1 = 1d / Dt;
        var comp_1 = MSigma.Select((row,i) => row.Select((el,j) => el * q_1[j]).Sum()).ToArray();
        var result = b.Select((el, i) => el + coef_1 * comp_1[i]);
        return [.. result];
    }

    public double EvaluateDiscrepancy(ReadOnlySpan<VectorT> vertices, Func<VectorT,double> u)
    {
        double discrepancy = 0d;
        int n = 0;
        string format = "E3";
        string separator = "\t";
        foreach(var vertex in vertices)
        {
            double value = 0;
            if (CalculateFunctionAtPoint(vertex, out value))
            {
                Console.WriteLine($" {vertex.AsString(format, separator)}{separator}{value.ToString(format)}{separator}{u(vertex).ToString(format)}{separator}{Math.Abs(value - u(vertex)):E3}");
                ++n;
                discrepancy += Math.Abs(value - u(vertex)) * Math.Abs(value - u(vertex));
            }
            else
                Console.WriteLine($"{vertex.AsString(format, separator)}{separator}not found");
        }
        
        discrepancy = Math.Sqrt(discrepancy/n);
        return discrepancy;
    }

    public bool CalculateFunctionAtPoint(VectorT point, out double value)
    {
        value = 0d;
        foreach (var element in Mesh!.Elements)
        {
            var vertices = element.Geometry.VertexNumber.Select(i => Mesh.Vertices[i]).ToArray();
            if (element.Geometry.IsPointInElement(point, vertices))
            {
                var localSolution = element.DOFs.Select(dof => Solution![dof]).ToArray();
                if(element is IFiniteElementScalarEllipticProblemCalculation<VectorT> scalarElem)
                    value = scalarElem.CalcResultAtPoint(vertices, localSolution, point);
                return true;
            }
        }
        return false;
    }

    private Dimension dimension => typeof(VectorT) switch
    {
        Type t when t == typeof(Vector1D) => Dimension.D1,
        Type t when t == typeof(Vector2D) => Dimension.D2,
        Type t when t == typeof(Vector3D) => Dimension.D3,
        _ => throw new Exception("Invalid vector type")
    };

    private GeometryType meshType;

    private BasisType basisType;

    private int basisOrder;

    // public void InputUserDefinedData()
    // {
    //     var GeometryTypesForDimension = new Dictionary<Dimension, GeometryType[]>()
    //     {
    //         {Dimension.D2, new GeometryType[] {GeometryType.Triangle,GeometryType.Quadrangle, GeometryType.Rectangle} },
    //         {Dimension.D3, new GeometryType[] {GeometryType.Hexahedron, GeometryType.Parallelepiped ,GeometryType.Tetrahedron} },
    //     };

    //     Console.WriteLine("Choose Mesh type");

    //     foreach (GeometryType g in GeometryTypesForDimension[dimension])
    //        Console.WriteLine($"{g} : {(int)g}");

    //     meshType = (GeometryType)int.Parse(Console.ReadLine()!);

    //     foreach (BasisType b in Enum.GetValues(typeof(BasisType)))
    //        Console.WriteLine($"{b} : {(int)b}");

    //     basisType = (BasisType)int.Parse(Console.ReadLine()!);

    //     Console.WriteLine($"Choose basis order");

    //     basisOrder = int.Parse(Console.ReadLine()!);

    //     if (basisOrder < 1) throw new Exception();
    // }

    public void LoadMaterials(string folder, string file)
    {
        var materialsPath = Path.Join(folder, file);
        Materials = MaterialsReader.ReadMaterials<VectorT>(materialsPath, PDE_Type.Elliptic, FieldType.Scalar, CoordinateSystem.Cartesian);
    }
    public void Solve()
    {

        //string[] fileNames = ["Mesh.txt", "MeshFragmentation.txt", "Edges.txt"]; //Console.ReadLine()!.Split(' ');
        // var materialsfile = "materials5.json";
        // var materialsFolder = "TetrahedronHierarchical";
        // var materialsPath = Path.Join(materialsFolder,materialsfile);
        // var Materials = MaterialsReader.ReadMaterials<VectorT>(materialsPath, PDE_Type.Elliptic, FieldType.Scalar, CoordinateSystem.Cartesian);

        //PseudoRegularMeshBuilder builder = new PseudoRegularMeshBuilder();

        //Mesh = builder.BuildMesh<VectorT>(dimension, meshType, basisType, basisOrder, fileNames);

        //var Materials = MaterialsReader.ReadMaterials<VectorT>("material1.json", PDE_Type.Elliptic, FieldType.Scalar, CoordinateSystem.Cartesian);

        DofsEnumerator.EnumerateMeshDofs(Mesh!);

        var Matrix = MatrixProfileBuilder.BuildMatrixProfile<double, VectorT>(Mesh!);
        var Pr = new Vector<double>(new double[Matrix.N]);

        foreach (var element in Mesh!.Elements)
        {
            if(element is IFiniteElementScalarEllipticProblemCalculation<VectorT> scalarElem)
            {
                var vertices = element.Geometry.VertexNumber.Select(i => Mesh.Vertices[i]).ToArray();

                if(Materials[element.Material] is SolidMaterialForScalarEllipticProblem<VectorT> solidMaterial)
                {
                    // var localMatrix = calcLocalMatrix(scalarElem.CalcLocalMassMatrix(vertices,solidMaterial.Gamma),
                    //                                   scalarElem.CalcLocalStiffnessMatrix(vertices,solidMaterial.Lambda));

                    //SLAEAssemblyAlgorhitms.AddLocalMatrix(Matrix, localMatrix, element.DOFs, element.SortedDofIndices);

                    var localRightPart = scalarElem.CalcLocalRightPart(vertices,
                                                                    solidMaterial.F);

                    SLAEAssemblyAlgorhitms.AddLocalRightPart(Pr, localRightPart, element.DOFs);
                }
            }
            
        }
        foreach (var boundary in Mesh.Boundaries)
        {
            if(boundary is IBoundaryConditionScalarEllipticProblemCalculation<VectorT> scalarCondition)
            {
                var vertices = boundary.Geometry.VertexNumber.Select(i => Mesh.Vertices[i]).ToArray();
                var material = Materials[boundary.Material];

                if(material is NeumannConditionForScalarEllipticProblem<VectorT> neumannMetarial)
                {
                    var localRightPart = scalarCondition.CalcLocalRightPartForNeumannCondition(vertices, neumannMetarial.Theta);

                    SLAEAssemblyAlgorhitms.AddLocalRightPart(Pr, localRightPart, boundary.DOFs);
                }
                else if(material is RobinConditionForScalarEllipticProblem<VectorT> robinMaterial)
                {
                    var localMatrix = scalarCondition.CalcLocalMatrixForRobinCondition(vertices, robinMaterial.Beta);

                    SLAEAssemblyAlgorhitms.AddLocalMatrix(Matrix, localMatrix, boundary.DOFs, boundary.SortedDofIndices);

                    var localRightPart = scalarCondition.CalcLocalRightPartForRobinCondition(vertices, robinMaterial.Beta, robinMaterial.UBeta);

                    SLAEAssemblyAlgorhitms.AddLocalRightPart(Pr, localRightPart, boundary.DOFs);
                }
            }
        }

        foreach (var boundary in Mesh.Boundaries)
        {
            var material = Materials[boundary.Material];
            if (material is DirichletConditionForScalarEllipticProblem<VectorT> dirichletMaterial)
            {
                var vertices = boundary.Geometry.VertexNumber.Select(i => Mesh.Vertices[i]).ToArray();
                double[] localRightPart;
                if(boundary is IBoundaryConditionScalarEllipticProblemCalculation<VectorT> scalarCondition)
                    localRightPart = scalarCondition.CalcLocalRightPartForDirichletCondition(vertices, dirichletMaterial.Ug);
                else throw new ArgumentException();
                SLAEAssemblyAlgorhitms.ApplyDirichletConditions(Matrix,Pr, localRightPart, boundary.DOFs);
            }
        }

        var solver = new LOSSolver("LOS.txt");

        Solution = solver.Solve(Preconditioning.Diagonal, Matrix, Pr).components;

        Console.WriteLine("Done");
    }
}