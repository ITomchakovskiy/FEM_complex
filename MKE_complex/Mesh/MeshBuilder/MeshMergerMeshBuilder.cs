using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using MKE_complex.FiniteElements;
using MKE_complex.FiniteElements.Elements;
using MKE_complex.FiniteElements.FiniteElementGeometry._2D;
using MKE_complex.FiniteElements.FiniteElementGeometry._3D;
using MKE_complex.Vector;

namespace MKE_complex.Mesh.MeshBuilder;
public class MeshMergerMeshBuilder : IMeshBuilder
{
    public IFiniteElementMesh<Vector3D> BuildMesh(string fileName)
    {
        var reader = new StreamReader(fileName);
        reader.ReadLine();
        int verticesCount = int.Parse(reader.ReadLine()!.Split(' ').FirstOrDefault()!);
        var vertices = new List<Vector3D>(verticesCount);
        for(int i = 0; i < verticesCount; ++i)
        {
            double[] coordinates = [.. reader.ReadLine()!.Split('\t').Select(double.Parse)];
            vertices.Add(new(coordinates[0],coordinates[1],coordinates[2]));
        }
        var elementsCount = int.Parse(reader.ReadLine()!.Split(' ').FirstOrDefault()!);
        var elementsData = new (string type, int order, int domain, int material, int[] indices)[elementsCount];
        for(int i = 0; i < elementsCount; ++i)
        {
            string[] line = reader.ReadLine()!.Split(' ');
            string type = line[0];
            int order = int.Parse(line[1]); order = order == 0 ? 3 : order;
            int domain = int.Parse(line[2]);
            int material = int.Parse(line[3]);
            int count = int.Parse(line[4]);
            int[] indices = new int[count];
            for(int j = 0; j < count; ++j)
            {
                indices[j] = int.Parse(line[5+j]);
            }
            elementsData[i] = (type, order, domain, material, indices);
        }
        var volumeCount = int.Parse(reader.ReadLine()!.Split(' ').FirstOrDefault()!);
        Dictionary<int, string> volumes = [];
        for(int i = 0; i < volumeCount; ++i)
        {
            var line = reader.ReadLine()!.Split(' ').ToArray();
            int key = int.Parse(line[0]);
            string value = line[1];
            volumes[key] = value;
        }
        var boundaryCount = int.Parse(reader.ReadLine()!.Split(' ').FirstOrDefault()!);
        Dictionary<int, string> boundaries = [];
        for(int i = 0; i < boundaryCount; ++i)
        {
            var line = reader.ReadLine()!.Split(' ').ToArray();
            int key = int.Parse(line[0]);
            string value = line[1];
            boundaries[key] = value;
        }
        reader.Close();

        List<IFiniteElement<Vector3D>> Elements = [];
        List<IBoundaryCondition<Vector3D>> Boundaries = [];
        foreach(var data in elementsData)
        {
            switch(data.type)
            {
                case "Tetrahedron" :
                    {
                        Elements.Add((IFiniteElement3D)FiniteElementsCreator.CreateFiniteElement(GeometryType.Tetrahedron, BasisType.Hierarchical, data.order, volumes[data.material], new Tetrahedron(data.indices)));
                        break;
                    }
                case "Triangle" :
                    {
                         Boundaries.Add((IBoundaryCondition3D)FiniteElementsCreator.CreateBoundaryCondition(GeometryType.TriangleBoundary, BasisType.Hierarchical, data.order, boundaries[data.material], new TriangleBoundary(data.indices)));
                         break;
                    }
                
            }
        }

        return new FiniteElementMesh<Vector3D>(vertices, (List<IFiniteElement<Vector3D>>)Elements, Boundaries);
    }
}