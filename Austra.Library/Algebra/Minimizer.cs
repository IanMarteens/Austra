namespace Austra.Library;

/// <summary>Contains minimization algorithms.</summary>
/// <remarks>Initialises a new instance of the <see cref="Minimizer"/> class.</remarks>
public sealed class Minimizer(Func<DVector, double> target, Func<DVector, DVector> gradient)
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="initialGuess"></param>
    /// <param name="accuracy"></param>
    /// <param name="maxIterations"></param>
    /// <returns></returns>
    /// <exception cref="ConvergenceException"></exception>
    public DVector Minimize(DVector initialGuess, double accuracy = 1e-9, int maxIterations = 100)
    {
        DVector x = initialGuess;
        for (int i = 0; i < maxIterations; i++)
        {
            DVector grad = gradient(x);
            if (grad.Norm() < accuracy)
                return x;
            x -= grad * (target(x) / grad.Squared());
        }
        throw new ConvergenceException();
    }
}
