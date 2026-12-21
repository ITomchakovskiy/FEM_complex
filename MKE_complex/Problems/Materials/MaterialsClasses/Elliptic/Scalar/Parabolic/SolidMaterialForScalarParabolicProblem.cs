using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Flee.PublicTypes;
using MKE_complex.Vector;

namespace MKE_complex.Problems.Materials.MaterialsClasses.Elliptic.Scalar.Parabolic;

[Material(PDE_Type.Parabolic, MaterialType.Solid, FieldType.Scalar)]
public class SolidMaterialForScalarParabolicProblem<VectorT> : IMaterial<VectorT> where VectorT : VectorBase<double, VectorT>
{
    public string Name { get; init; }
    private IGenericExpression<double> lambdaExp;
    private IGenericExpression<double> gammaExp;
    private IGenericExpression<double> fExp;
    private IGenericExpression<double> sigmaExp;

    private string[] coordinates;

    private ExpressionContext context;

    private double EvaluateExpression(IGenericExpression<double> expression, VectorT point, double t)
    {
        int dim = point.N;
        for(int i = 0;i<dim;++i)
            context.Variables[coordinates[i]] = point.components[i];
        context.Variables[coordinates[3]] = t;
        return expression.Evaluate();
    }

    public double Lambda(VectorT point, double t) => EvaluateExpression(lambdaExp, point, t);

    public double Gamma(VectorT point, double t) => EvaluateExpression(gammaExp, point, t);

    public double Sigma(VectorT point, double t) => EvaluateExpression(sigmaExp, point, t);

    public double F(VectorT point, double t) => EvaluateExpression(fExp, point, t);

    public SolidMaterialForScalarParabolicProblem(string name, string lambda, string gamma, string sigma, string f, string[] coordinates)
    {
        Name = name;

        context = new ExpressionContext();
        context.Imports.AddType(typeof(Math));

        this.coordinates = coordinates;

        context.Variables[coordinates[0]] = 0d;
        context.Variables[coordinates[1]] = 0d;
        context.Variables[coordinates[2]] = 0d;
        context.Variables[coordinates[3]] = 0d;

        lambdaExp = context.CompileGeneric<double>(lambda);

        gammaExp = context.CompileGeneric<double>(gamma);

        sigmaExp = context.CompileGeneric<double>(sigma);

        fExp = context.CompileGeneric<double>(f);
    }

    public SolidMaterialForScalarParabolicProblem(MaterialFileInfo fileInfo, string[] coordinates) : 
    this(fileInfo.Name, fileInfo.Functions["Lambda"], fileInfo.Functions["Gamma"], fileInfo.Functions["Sigma"], fileInfo.Functions["F"], coordinates) {}
}