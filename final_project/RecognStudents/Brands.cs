using System;

namespace NeuralNetwork1
{
    public enum Letter : byte
    {
        alpha = 0, beta, gamma, delta, epsilon, omega, teta, pi, psi, nu, undef
    }

    public static class BrandMap
    {
        public static int FromFileName(string fileNameNoExt)
        {
            string s = fileNameNoExt.ToUpperInvariant();

            if (s.StartsWith("a")) return (int)Letter.alpha;
            if (s.StartsWith("b")) return (int)Letter.beta;
            if (s.StartsWith("g")) return (int)Letter.gamma;
            if (s.StartsWith("d")) return (int)Letter.delta;
            if (s.StartsWith("e")) return (int)Letter.epsilon;
            if (s.StartsWith("t")) return (int)Letter.teta;
            if (s.StartsWith("p") || s[1]=='s') return (int)Letter.psi;
            if (s.StartsWith("p")) return (int)Letter.pi;
            if (s.StartsWith("n")) return (int)Letter.nu;
            if (s.StartsWith("o")) return (int)Letter.omega;

            throw new Exception("Не смог определить класс по имени файла: " + fileNameNoExt);
        }
    }
}
