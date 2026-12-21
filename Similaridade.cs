namespace CacheEstudo;

// Similaridade de cosseno entre dois vetores, de -1 a 1.
public static class Similaridade
{
    // Mede o quanto dois vetores apontam para a mesma direcao.
    public static double Cosseno(float[] a, float[] b)
    {
        double produto = 0, normaA = 0, normaB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            produto += a[i] * b[i];
            normaA += a[i] * a[i];
            normaB += b[i] * b[i];
        }
        return produto / (Math.Sqrt(normaA) * Math.Sqrt(normaB));
    }
}