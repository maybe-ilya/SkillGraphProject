namespace SGP.Core
{
    public interface IFactory<out TOut>
    {
        TOut Create();
    }

    public interface IFactory<out TOut, in TIn>
    {
        TOut Create(TIn graphName);
    }

    public interface IFactory<out TOut, in TIn1, in TIn2>
    {
        TOut Create(TIn1 inputParam1, TIn2 inputParam2);
    }
}