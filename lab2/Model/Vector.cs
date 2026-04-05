using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2.Model
{
    public class Vector
    {
        public double X {  get; set; }
        public double Y { get; set; }

        public double Length { get
            {
                return GetPolarRadius();  
            } 
        }

        public Vector(double x, double y) 
        { 
            X = x; Y = y; 
        }

        public double Key => GetAngleWithOx();

        public double GetPolarRadius()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public double GetPolarAngle()
        {
            return Math.Atan2(Y, X);
        }

        public double GetAngleWithOx()
        {
            double angle = Math.Atan2(Y, X) * (180 / Math.PI);
            return angle < 0 ? angle + 360 : angle;
        }

        public Vector Multiply(double scalar)
        {
            return new Vector(X * scalar, Y * scalar);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public override bool Equals(object obj)
        {
            if (obj is Vector other)
            {
                return X == other.X && Y == other.Y;
            }
            return false;
        }

        public override string ToString()
        {
            return $"Vector [Key: {Key}]: (X: {X:F2}, Y: {Y:F2})";
        }
    }
}
