using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Flee.PublicTypes;
using MKE_complex.FiniteElements;
using MKE_complex.FiniteElements.Elements;
using MKE_complex.FiniteElements.Elements.BasisFunctions._3D.Scalar.Lagrangian;
using MKE_complex.FiniteElements.Elements.BasisFunctions.LocalCoordinates._3D;
using MKE_complex.FiniteElements.Elements.ElementsClasses._3D.Hierarchical;
using MKE_complex.FiniteElements.Elements.ElementsClasses._3D.Lagrangian;
using MKE_complex.FiniteElements.FiniteElementGeometry._3D;
using MKE_complex.Mesh;
using MKE_complex.Mesh.MeshBuilder;
using MKE_complex.Problems;
using MKE_complex.Problems.Materials;
using MKE_complex.Vector;
using Xunit;

namespace MKE_complex.Tests
{
    public class TetrahedronHierarchicalTest
    {

        FiniteElementMesh<Vector3D> Mesh1()
        {
            Vector3D[] vertices = [new(0d, 0d, 0d),
                                   new(10d, 0d, 0d),
                                   new(0d, 10d, 0d),
                                   new(0d,0d,10d)];

            IFiniteElement<Vector3D>[] elements = [FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, 3, "m",new Tetrahedron([0,1,2,3]))];

            IBoundaryCondition<Vector3D>[] boundaries = [FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([0,1,2])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([0,1,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([0,2,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([1,2,3]))];
            
            return new FiniteElementMesh<Vector3D>(vertices.ToList(),elements.ToList(),boundaries.ToList());
        }

        FiniteElementMesh<Vector3D> Mesh12()
        {
            Vector3D[] vertices = [new(0d, 0d, 0d),
                                   new(10d, 0d, 0d),
                                   new(0d, 10d, 0d),
                                   new(0d,0d,10d),
                                   new(10d,10d,10d)];

            IFiniteElement<Vector3D>[] elements = [FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, 3, "m",new Tetrahedron([0,1,2,3])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, 3, "m",new Tetrahedron([1,2,3,4]))];

            IBoundaryCondition<Vector3D>[] boundaries = [FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([0,1,2])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([0,1,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([0,2,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([4,1,2])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([4,1,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed", new TriangleBoundary([4,2,3])),
                                                         ];
            
            return new FiniteElementMesh<Vector3D>(vertices.ToList(),elements.ToList(),boundaries.ToList());
        }

        FiniteElementMesh<Vector3D> Mesh2()
        {
            Vector3D[] vertices = [new(0d, 0d, 0d),
                                   new(10d, 0d, 0d),
                                   new(0d, 10d, 0d),
                                   new(10d, 10d, 0d),
                                   new(0d, 0d, 10d),
                                   new(10d, 0d, 10d)];

            IFiniteElement<Vector3D>[] elements = [FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, 3, "m1",new Tetrahedron([0,2,3,4])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, 3, "m1",new Tetrahedron([0,1,3,4])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, 3, "m2",new Tetrahedron([1,3,4,5]))];

            IBoundaryCondition<Vector3D>[] boundaries = [FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed1", new TriangleBoundary([0,2,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed1", new TriangleBoundary([0,1,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed2", new TriangleBoundary([0,2,4])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed3", new TriangleBoundary([1,3,5])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed4", new TriangleBoundary([0,1,4])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed5", new TriangleBoundary([1,4,5])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed6", new TriangleBoundary([2,3,4])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, 3, "ed7", new TriangleBoundary([3,4,5]))];
            
            return new FiniteElementMesh<Vector3D>(vertices.ToList(),elements.ToList(),boundaries.ToList());
        }

        FiniteElementMesh<Vector3D> Mesh3()
        {
            int order = 3;
            Vector3D[] vertices = [new(0d, 0d, 0d),
                                   new(10d, 0d, 0d),
                                   new(0d, 10d, 0d),
                                   new(10d, 10d, 0d),
                                   new(0d, 0d, 10d),
                                   new(10d, 0d, 10d),
                                   new(0d,10d,10d),
                                   new(10d,10d,10d)];

            IFiniteElement<Vector3D>[] elements = [FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, order, "m1",new Tetrahedron([0,2,3,4])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, order, "m1",new Tetrahedron([0,1,3,4])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, order, "m1",new Tetrahedron([1,3,4,5])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, order, "m1",new Tetrahedron([2,3,4,6])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, order, "m1",new Tetrahedron([3,4,5,7])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, order, "m1",new Tetrahedron([3,4,6,7]))];

            IBoundaryCondition<Vector3D>[] boundaries = [FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([0,2,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([0,1,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([0,2,4])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([1,3,5])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([0,1,4])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([1,4,5])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([2,4,6])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([3,5,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([2,3,6])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([3,6,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([4,5,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, order, "ed1", new TriangleBoundary([4,6,7])),];
            
            return new FiniteElementMesh<Vector3D>(vertices.ToList(),elements.ToList(),boundaries.ToList());
        }

        FiniteElementMesh<Vector3D> SingleTetrahedron(BasisType basis, int order, double Length)
        {
            Vector3D[] vertices = [new(0d, 0d, 0d),
                                   new(Length, 0d, 0d),
                                   new(Length/2d, Length*Math.Sqrt(3d)/2d, 0d),
                                   new(Length/2d,Length * Math.Sqrt(3d)/6d, Length * Math.Sqrt(2d/3d))
                                   ];

            IFiniteElement<Vector3D>[] elements = [FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, basis, order, "m1",new Tetrahedron([0,1,2,3]))];
                                                   

            IBoundaryCondition<Vector3D>[] boundaries = [FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([0,1,2])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([0,1,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([0,2,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([1,2,3])),
                                                         ];
            
            return new FiniteElementMesh<Vector3D>(vertices.ToList(),elements.ToList(),boundaries.ToList());
        }

        FiniteElementMesh<Vector3D> CubeMesh2(BasisType basis, int order, double Length)
        {
            Vector3D[] vertices = [new(0d, 0d, 0d),
                                   new(Length, 0d, 0d),
                                   new(0d, Length, 0d),
                                   new(Length, Length, 0d),
                                   new(0d, 0d, Length),
                                   new(Length, 0d, Length),
                                   new(0d,Length,Length),
                                   new(Length,Length,Length)];

            IFiniteElement<Vector3D>[] elements = [FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, basis, order, "m1",new Tetrahedron([0,1,2,4])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, basis, order, "m1",new Tetrahedron([1,2,3,7])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, basis, order, "m1",new Tetrahedron([1,4,5,7])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, basis, order, "m1",new Tetrahedron([1,2,4,7])),
                                                   FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, basis, order, "m1",new Tetrahedron([2,4,6,7])),
                                       ];

            IBoundaryCondition<Vector3D>[] boundaries = [FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([0,2,4])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([2,4,6])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([1,5,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([1,3,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([0,1,4])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([1,4,5])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([2,3,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([2,6,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([0,1,2])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([1,2,3])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([4,6,7])),
                                                         FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, basis, order, "ed1", new TriangleBoundary([4,5,7])),];
            
            return new FiniteElementMesh<Vector3D>(vertices.ToList(),elements.ToList(),boundaries.ToList());
        }

        Vector3D[] PointsOnRectangle(Vector3D A, Vector3D B, Vector3D h)
        {
            var dif = B - A;
            int k_x = (int)(dif.X / h.X);
            int k_y = (int)(dif.Y / h.Y);
            int k_z = (int)(dif.Z / h.Z);
            Vector3D[] res = new Vector3D[(k_x + 1) * (k_y + 1) * (k_z + 1)];
            for (int i = 0; i < k_z; ++i)
            {
                double z = A.Z + i * h.Z;
                for (int j = 0; j < k_y; ++j)
                {
                    double y = A.Y + j * h.Y;
                    for(int p = 0; p < k_x; ++p)
                    {
                        double x = A.X + p * h.X;
                        res[i * (k_x + 1) * (k_y + 1) + j * (k_x + 1) + p] = new(x, y, z);
                    }
                    {
                        double x = B.X;
                        res[i * (k_x + 1) * (k_y + 1) + j * (k_x + 1) + k_x] = new(x, y, z);
                    }
                }
                {
                    double y = B.Y;
                    for(int p = 0; p < k_x; ++p)
                    {
                        double x = A.X + p * h.X;
                        res[i * (k_x + 1) * (k_y + 1) + k_y * (k_x + 1) + p] = new(x, y, z);
                    }
                    {
                        double x = B.X;
                        res[i * (k_x + 1) * (k_y + 1) + k_y * (k_x + 1) + k_x] = new(x, y, z);
                    }
                }
            }
            {
                double z = B.Z;
                for (int j = 0; j < k_y; ++j)
                {
                    double y = A.Y + j * h.Y;
                    for(int p = 0; p < k_x; ++p)
                    {
                        double x = A.X + p * h.X;
                        res[k_z * (k_x + 1) * (k_y + 1) + j * (k_x + 1) + p] = new(x, y, z);
                    }
                    {
                        double x = B.X;
                        res[k_z * (k_x + 1) * (k_y + 1) + j * (k_x + 1) + k_x] = new(x, y, z);
                    }
                }
                {
                    double y = B.Y;
                    for(int p = 0; p < k_x; ++p)
                    {
                        double x = A.X + p * h.X;
                        res[k_z * (k_x + 1) * (k_y + 1) + k_y * (k_x + 1) + p] = new(x, y, z);
                    }
                    {
                        double x = B.X;
                        res[k_z * (k_x + 1) * (k_y + 1) + k_y * (k_x + 1) + k_x] = new(x, y, z);
                    }
                }
            }
            res[^1] = B;
            return res;
        }

        public double EvaluateDiscrepancyGaussParallelepiped(Vector3D A, Vector3D B, Vector3D H, Func<Vector3D,double> u, Func<Vector3D, (bool isCalculated, double value)> CalculateFunctionAtPoint)
        {
            double[] localPoints1D = [-Math.Sqrt(3d/5d), 0d, Math.Sqrt(3d/5d) ];
            double[] weights1D = [5d/9d,8d/9d,5d/9d];

            Vector3D LocalPointToGlobal(Vector3D local, Vector3D a, Vector3D b)
            {
                var local01 = (local + new Vector3D(1d,1d,1d)) / 2d;
                Vector3D point = new(local01.X*(b.X-a.X) + a.X,
                                     local01.Y*(b.Y-a.Y) + a.Y,
                                     local01.Z*(b.Z-a.Z) + a.Z);
                return point;
            }

            Vector3D[] localPoints = new Vector3D[localPoints1D.Length * localPoints1D.Length * localPoints1D.Length];

            double[] weights = new double[weights1D.Length * weights1D.Length * weights1D.Length];

            for(int i = 0; i < localPoints1D.Length; ++i)
            {
                for(int j = 0; j < localPoints1D.Length; ++j)
                {
                    for(int p = 0; p < localPoints1D.Length; ++p)
                    {
                        localPoints[i*localPoints1D.Length*localPoints1D.Length + j*localPoints1D.Length + p] = new(localPoints1D[p], 
                                                                                                                    localPoints1D[j],
                                                                                                                    localPoints1D[i]);
                        weights[i*localPoints1D.Length*localPoints1D.Length + j*localPoints1D.Length + p] = weights1D[i]*
                                                                                                            weights1D[j]*
                                                                                                            weights1D[p];
                    }
                }
            }

            int Nx = (int)((B.X - A.X) / H.X);
            int Ny = (int)((B.Y - A.Y) / H.Y);
            int Nz = (int)((B.Z - A.Z) / H.Z);

            H = new((B.X - A.X) / Nx, 
                    (B.Y - A.Y) / Ny, 
                    (B.Z - A.Z) / Nz);

            double discrepancy = 0;

            double[] discrepancies = new double[Nz];

            //for(int i = 0; i < Nz; ++i)
            Parallel.For(0, Nz, i =>
            {
                double Z = A.Z + H.Z * i;
                for(int j = 0; j < Ny; ++j)
                {
                    double Y = A.Y + H.Y * j;
                    for(int p = 0; p < Nx; ++p)
                    {
                        double X = A.X + H.X * p;

                        Vector3D a = new(X,Y,Z);
                        Vector3D b = a + H;
                        double localDiscrepancy = 0d;
                        for(int q = 0; q < localPoints.Length; ++q)
                        {
                            var point = LocalPointToGlobal(localPoints[q],a,b);
                            //VectorT pointT;
                            var weight = weights[q];

                            var uNumeric = CalculateFunctionAtPoint(point);

                            if (uNumeric.isCalculated)
                            {
                                //Console.WriteLine($" {pointT.AsString(format, separator)}{separator}{value.ToString(format)}{separator}{u(point).ToString(format)}{separator}{Math.Abs(value - u(point)):E3}");
                                localDiscrepancy += (uNumeric.value - u(point)) * (uNumeric.value - u(point)) * weight;
                            }
                        }

                        discrepancies[i] += localDiscrepancy;

                        //discrepancy += localDiscrepancy;
                    }
                }
            });

            discrepancy = Math.Sqrt(discrepancies.Sum() * H.X * H.Y * H.Z / 8d);

            return discrepancy;
        }

        private void BuildTrueLagrangianSolution(ScalarEllipticProblem<Vector3D> problem, Func<Vector3D,double> u)
        {
            var elements = problem.Mesh.Elements;
            int ielem = 0;
            for(int i = 0; i < problem.Solution.Length; ++i) problem.Solution[i] = 0d;
            foreach(var elem in elements.ToArray().OfType<TetrahedronScalarLagrangianFiniteElement>())
            {
                //var lagrangianLocal = elem.LocalLagrangianVerticesAtDofs();
                var vertices = elem.Geometry.VertexNumber.Select(i => problem.Mesh.Vertices[i]).ToArray();
                var A = vertices[0]; var B = vertices[1]; var C = vertices[2]; var D = vertices[3];
                //var lagrangianGlobal = lagrangianLocal.Select(i => TetrahedronLocalCoordinates.LocalCoordinatesToGlobal(vertices, i)).ToArray();
                Vector3D[] lagrangianGlobal = [A,B,C,D,(A+B)/2d,(A+C)/2d,(A+D)/2d,(B+C)/2d,(B+D)/2d,(C+D)/2d];
                int[] ElementIndex = new int[problem.Solution.Length];
                for(int i = 0; i < lagrangianGlobal.Length; ++i)
                {
                    var prev = problem.Solution[elem.DOFs[i]];
                    var cur = u(lagrangianGlobal[i]);
                    if( prev == 0d );
                    else
                    {
                        var relDiscrepancy = Math.Abs(prev - cur) / Math.Max(Math.Abs(prev), Math.Abs(cur));
                        //Console.WriteLine(relDiscrepancy);
                        if(relDiscrepancy >= 1.0E-5)
                        {
                            var prvInd = ElementIndex[elem.DOFs[i]];
                            int dof = elem.DOFs[i];
                        }
                    }
                    ElementIndex[elem.DOFs[i]] = ielem;
                    problem.Solution[elem.DOFs[i]] = u(lagrangianGlobal[i]);
                }
                ++ielem;
            }
        }

        private double CalcMinDistance(IFiniteElementMesh<Vector3D> mesh)
        {
            var vertices = mesh.Vertices.ToArray();
            return vertices.Min(v1 => vertices.Where(v2 => v2 != v1).Min(v2 => (v2 - v1).Norm()));
        }


        private void TestFunc(int refinement, string filename, StreamWriter writer)
        {
            BasisType basis = BasisType.Hierarchical; int order = 3; double h = 3d;
            //BasisType basis = BasisType.Hierarchical; int order = 3; double h = 1d;
            double Length = 10d;
            int scheme = 3;
            //var filename = "TetrTest1_11";

            //var materialsfile = "CubicTest" + ".json";
            //var materialsfile = "CubicTestCompl3" + ".json";
            //var materialsfile = "CubicTestCompl2" + ".json";
            //var materialsfile = "CubicTestCompl4" + ".json";
            var materialsfile = "CubicTestComplSh" + ".json";
            //var materialsfile = "CylindricTest3" + ".json";
            //var materialsfile = "CylindricTestSh" + ".json";

            //var materialsfile = "Cubic.json";
            var materialsFolder = "MeshMergerTests";

            Assembly assembly = Assembly.GetExecutingAssembly();

            FiniteElementsCreator.LoadFiniteElementTypes(assembly);

            MaterialCreator.LoadMaterialsAssemblyInfo(assembly);

            //var Mesh = CubeMesh2(basis, order, Length);

            var builder = new MeshMergerMeshBuilder();

            

            var Mesh = builder.BuildMesh("input/MeshMergerMeshes/" + filename + ".Telma");

            //var Mesh = SingleTetrahedron(basis, order, Length);

            for(int i = 0; i < refinement; ++i)
                Mesh = (FiniteElementMesh<Vector3D>)Mesh.Refine();


            var problem = new ScalarHierarchicalEllipticProblem<Vector3D>
            //var problem = new ScalarEllipticProblem<Vector3D>
            {
                Mesh = Mesh
            };

            problem.LoadMaterials(materialsFolder, materialsfile);

            problem.Solve();

            //var points = PointsOnRectangle(new(h/2d, h/2d, h/2d), new(20-h/2d, 10d-h/2d,10d-h/2d), new(h, h, h));
            //var points = PointsOnRectangle(new(-2d + h/2d, -5d + h/2d, h/2d), new(5d - h/2d,5d - h/2d,5d - h/2d), new(h, h, h));

            double A(Vector3D point)
            {
                double x = point.X, y = point.Y, z = point.Z;
                //return point.X * point.X + 2d * point.Y * point.Y + 3d * point.Y * point.Z;
                // if(x + z <= 10d)
                //     return x*x*x + 2d*y*y*y + 3d*z*z*y;
                // return x*x*x + 2d*y*y*y + 3d*z*z*y - (3d/4d*x*x + 3d/2d*z*y)*(x+z-10);

                //return y*y*y*y;

                //return Math.Sin(x/5d) * Math.Cos(y/5d) * Math.Sin(z/5d);

                //return Math.Exp((x + y + z) / 5d);
                //return x*x*x + y*y*y + z*z*z;
                //return x*x*x;

                //return x*x*y + 5.0*y*y*z;
                // if(x <= 10d)
                //     return x*x*x + 2.0*y*y*y + 3.0*z*z*y;
                // else
                //     return 4.0 * x*x*x - 30.0 * x*x + 2.0*y*y*y + 3.0*z*z*y;
                //return x*x + 2.0*y*y + 3.0*y*z;
                //return y*y*y*y;
                return Math.Exp((x + y + z) / 10d);
                //return x*x*x + 2.0*y*y*y + 3.0*z*z*y;
            }

            //var discr2 = problem.EvaluateDiscrepancy(points, A, writer);

            //!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            //BuildTrueLagrangianSolution(problem,A);

            // (bool isCalculated, double value) CalculateFunctionAtPoint(Vector3D point)
            // {
            //     var isCalculated = problem.CalculateFunctionAtPoint(point, out double value);
            //     return (isCalculated, value);
            // }

            // var discr = EvaluateDiscrepancyGaussParallelepiped(new(0d,0d,0d),new(Length,Length,Length),
            //                                                   new(h,h,h), A, CalculateFunctionAtPoint);
            double discr  = 0d;
            if(problem.Mesh is IIntgrateMesh<Vector3D> iMesh)
                discr = iMesh.IntegrateDiscrepancy(A, problem.Solution, scheme);
        
            //var discr = IntegrationTest(problem, A);


            writer.WriteLine("discrepancy: " + discr);
            //writer.WriteLine()
            //Console.WriteLine("min distance between vertices: " + CalcMinDistance(problem.Mesh));
        }

        [Fact]
        public void Test1()
        {
            int maxRefinement1 = 1, maxRefinement2 = 1;
            //string[] filenames = ["CubeTest1", "TetrTest1", "TetrTest2", "TetrTest3", "CylindricTest1"];

            //string[] filenames = ["CylindricTest2"];
            string[] filenames = ["CubicTestCompl1"];
            using(var writer = new StreamWriter("OUTPUT"))
            {
                foreach(var filename in filenames)
                {
                    for(int refinement1 = 1; refinement1 <= maxRefinement1; ++refinement1)
                    {
                        for(int refinement2 = 1; refinement2 <= maxRefinement2; ++refinement2)
                            TestFunc(0, filename + $"_{refinement1}_{refinement2}", writer);

                    }
                }
            }
        }

        [Fact]
        public void Test2()
        {
            int refinement = 4;
            using(var writer = new StreamWriter("OUTPUT"))
            {
                for(int i = 0; i <= refinement; ++i)
                    //TestFunc(i,"CylindricTest2_1_1", writer);
                    TestFunc(i,"CubeTestCompl1_1_1", writer);
                    //TestFunc(i,"CylindricTest2_1_1", writer);
            }
        }
    }
}