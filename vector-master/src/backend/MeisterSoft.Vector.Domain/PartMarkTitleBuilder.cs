namespace MeisterSoft.Vector.Domain
{
    public static class PartMarkTitleBuilder
    {
        public static string Build(string parentMarkTitle, int index)
        {
            return parentMarkTitle + " " + (index + 1);
        }
    }
}
