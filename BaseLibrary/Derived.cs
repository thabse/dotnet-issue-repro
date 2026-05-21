using System.Diagnostics.CodeAnalysis;

namespace BaseLibrary;

public class Derived : BaseClass
{
    [SetsRequiredMembers]
    public Derived(string test)
    {
        Test = test;
    }
}
