namespace SGP.Core.Graphs
{
    public interface IGraphTopologyProvider
    {
        IGraphTopology GetGraphTopology(string graphName);
    }
}