using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.DataBus
{
    public class Matrix
    {
        public string dataTest = "default";
        public string name = "default";
        public List<float[]> data = new List<float[]>(); // Holds rows of float data

        // Constructor for easier initialization
        public Matrix(string name = "default", string dataTest = "default")
        {
            this.name = name;
            this.dataTest = dataTest;
            this.data = new List<float[]>();
        }

        public string GetShapeAsString()
        {
           return $"{data[0].Length} x {data.Count}";
        }
        
        // Method to add rows to matrix
        public void AddRow(float[] row)
        {
            data.Add(row);
        }
    }

}

