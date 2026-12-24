namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public sealed class HtmlTemplateRendererTests
{
    private readonly HtmlTemplateRenderer renderer = new();

    [TestMethod]
    public void RenderFromString_EscapedDollar_KeepsLiteralPlaceholder()
    {
        const string input = "$${Name}";

        string result = renderer.RenderFromString(input, new { Name = "Alex" });

        Assert.AreEqual("${Name}", result);
    }

    [TestMethod]
    public void RenderFromString_ValidProperty_ReplacesPlaceholder()
    {
        var model = new { Name = "Alex" };

        string result = renderer.RenderFromString("${Name}", model);

        Assert.AreEqual("Alex", result);
    }

    [TestMethod]
    public void RenderFromString_MultipleProperties_ReplacesAllPlaceholders()
    {
        var model = new { Name = "Alex", Age = 20 };

        string result = renderer.RenderFromString("${Name}, ${Age}", model);

        Assert.AreEqual("Alex, 20", result);
    }

    [TestMethod]
    public void RenderFromString_RepeatedProperty_ReplacesAllOccurrences()
    {
        var model = new { Age = 20 };

        string result = renderer.RenderFromString("${Age}-${Age}", model);

        Assert.AreEqual("20-20", result);
    }

    [TestMethod]
    public void RenderFromString_NestedProperty_ResolvesPath()
    {
        var model = new { User = new { Name = "Alex" } };

        string result = renderer.RenderFromString("${User.Name}", model);

        Assert.AreEqual("Alex", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyTemplate_ReturnsEmptyString()
    {
        var model = new { };

        string result = renderer.RenderFromString("", model);

        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_NullProperty_RendersEmptyString()
    {
        var model = new { Name = (string?)null };

        string result = renderer.RenderFromString("[${Name}]", model);

        Assert.AreEqual("[]", result);
    }

    [TestMethod]
    public void RenderFromString_TrueCondition_RendersIfBlock()
    {
        var model = new { Active = true };

        string result = renderer.RenderFromString("$if(Active)ok$endif", model);

        Assert.AreEqual("ok", result);
    }

    [TestMethod]
    public void RenderFromString_FalseCondition_SkipsIfBlock()
    {
        var model = new { Active = false };

        string result = renderer.RenderFromString("a$if(Active)ok$endif!", model);

        Assert.AreEqual("a!", result);
    }

    [TestMethod]
    public void RenderFromString_ElseBranch_RendersOnlySelectedBranch()
    {
        var model = new { Active = false };

        string result = renderer.RenderFromString("$if(Active)${Unknown}$elseno$endif", model);

        Assert.AreEqual("no", result);
    }

    [TestMethod]
    public void RenderFromString_NestedConditions_UseInnerFlag()
    {
        var model = new { A = true, B = false };

        string result = renderer.RenderFromString("$if(A)$if(B)x$elsey$endif$elsez$endif", model);

        Assert.AreEqual("y", result);
    }

    [TestMethod]
    public void RenderFromString_Collection_RendersAllItems()
    {
        var model = new { Items = new[] { new { Name = "A" }, new { Name = "B" } } };

        string result = renderer.RenderFromString("$foreach(var item in Items)<i>${item.Name}</i>$endfor", model);

        Assert.AreEqual("<i>A</i><i>B</i>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyCollection_SkipsBody()
    {
        var model = new { Items = Array.Empty<int>() };

        string result = renderer.RenderFromString("$foreach(var i in Items)${i}$endfor", model);

        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_NestedLoops_RestoreOuterScope()
    {
        var model = new { Rows = new[] { new { Id = 3, Cells = new[] { 1, 2 } } } };

        string result = renderer.RenderFromString("$foreach(var i in Rows)$foreach(var i in i.Cells)${i}$endfor:${i.Id}$endfor", model);

        Assert.AreEqual("12:3", result);
    }

    [TestMethod]
    public void RenderFromString_ConditionalLoop_FiltersItems()
    {
        var model = new { Flags = new[] { true, false } };

        string result = renderer.RenderFromString("$foreach(var x in Flags)$if(x)Y$elseN$endif$endfor", model);

        Assert.AreEqual("YN", result);
    }

    [TestMethod]
    public void RenderFromString_Markup_EncodesUserData()
    {
        var model = new { Text = "<b>&" };

        string result = renderer.RenderFromString("${Text}", model);

        Assert.AreEqual("&lt;b&gt;&amp;", result);
    }

    [TestMethod]
    public void RenderFromString_DirectiveInData_DoesNotReparseValue()
    {
        var model = new { Text = "${Name}" };

        string result = renderer.RenderFromString("${Text}", model);

        Assert.AreEqual("${Name}", result);
    }

    [DataTestMethod]
    [DataRow("$if(A)broken")]
    [DataRow("$foreach(var i in Items)")]
    [DataRow("$foreach(foo)$endfor")]
    [DataRow("$endif")]
    [DataRow("$else")]
    [DataRow("${Missing}")]
    [DataRow("${Name")]
    [DataRow("$if(Name)bad$endif")]
    [DataRow("$foreach(var x in Name)$endfor")]
    public void RenderFromString_InvalidExpression_ReportsCause(string template)
    {
        var model = new { Name = "Alex", A = true };

        var error = Assert.ThrowsException<FormatException>(() => renderer.RenderFromString(template, model));

        Assert.IsFalse(string.IsNullOrWhiteSpace(error.Message));
    }
}
