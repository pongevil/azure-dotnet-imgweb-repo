using System;

namespace CalculatorLib
{
    public class Calculator
    {
        // คืนค่าผลบวกของสองจำนวนเต็ม
        public int Add(int a, int b) => a + b;

        // เวอร์ชันทศนิยม (ถ้าต้องการ)
        public double Add(double a, double b) => a + b;

        // ผลบวกของหลายจำนวนเต็ม (รองรับ 0 ค่า => คืนค่า 0)
        public int Add(params int[] values)
        {
            if (values == null || values.Length == 0) return 0;
            int sum = 0;
            foreach (var v in values) sum += v;
            return sum;
        }
        public int Subtract(int a, int b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Cannot divide by zero.");
            return a / b;
        }
    }
}