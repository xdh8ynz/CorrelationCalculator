using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class Sample
    {
        private readonly List<double> _values;

        public Sample(List<double> values)
        {
            _values = new List<double>(values);
        }

        public double this[int index]
        {
            get
            {
                return _values[index];
            }
        }

        public List<double> Values
        {
            get { return new List<double>(_values); }
        }

        public int Count
        {
            get
            {
                return _values.Count;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return _values.Count() == 0;
            }
        }

        public static Sample operator -(Sample sample, double value)
        {
            List<double> result = new List<double>();
           
            for (int i=0; i<sample.Count; ++i)
            {
                result.Add(sample[i] - value);
            }

            return new Sample(result);
        }

        public static Sample operator *(Sample X, Sample Y)
        {
            if (X.Count != Y.Count)
            {
                throw new DifferentSamplesSizeException("Ошибка: выборки должны быть одинакового размера");
            }

            List<double> result = new List<double>();

            for (int i=0; i<X.Count; ++i)
            {
                result.Add(X[i] * Y[i]);
            }

            return new Sample(result);
        }
    }
}
