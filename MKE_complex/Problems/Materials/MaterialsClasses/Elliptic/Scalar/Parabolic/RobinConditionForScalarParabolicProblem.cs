using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Flee.PublicTypes;
using MKE_complex.Vector;

namespace MKE_complex.Problems.Materials.MaterialsClasses.Elliptic.Scalar.Parabolic;

[Material(PDE_Type.Parabolic, MaterialType.RobinCondition, FieldType.Scalar)]
public class RobinConditionForScalarParabolicProblem<VectorT> where VectorT : VectorBase<double, VectorT>
{
    public string Name { get; init; }

    private IGenericExpression<double> betaExp;

    private IGenericExpression<double> uBetaExp;

    private string[] coordinates;

    private ExpressionContext context;

    private double EvaluateExpression(IGenericExpression<double> expression, VectorT point, double t)
    {
        int dim = point.N;
        for (int i = 0; i < dim; ++i)
            context.Variables[coordinates[i]] = point.components[i];
        context.Variables[coordinates[3]] = t;
        return expression.Evaluate();
    }

    public double Beta(VectorT point, double t) => EvaluateExpression(betaExp, point, t);

    public double UBeta(VectorT point, double t) => EvaluateExpression(uBetaExp, point, t);


    public RobinConditionForScalarParabolicProblem(string name, string beta, string uBeta, string[] coordinates)
    {
        Name = name;

        context = new ExpressionContext();
        context.Imports.AddType(typeof(Math));

        this.coordinates = coordinates;

        context.Variables[coordinates[0]] = 0d;
        context.Variables[coordinates[1]] = 0d;
        context.Variables[coordinates[2]] = 0d;
        context.Variables[coordinates[3]] = 0d;

        betaExp = context.CompileGeneric<double>(beta);

        uBetaExp = context.CompileGeneric<double>(uBeta);
    }

    public RobinConditionForScalarParabolicProblem(MaterialFileInfo fileInfo, string[] coordinates) : 
    this(fileInfo.Name, fileInfo.Functions["Beta"], fileInfo.Functions["UBeta"], coordinates){}
}