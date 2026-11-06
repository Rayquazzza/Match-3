
public class GridService : IGridService
{
    public GridService()
    {
        GameServiceLocator.Register<IGridService>(this);
    }


}
