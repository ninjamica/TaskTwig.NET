using System;
using System.Globalization;
using System.IO.Hashing;
using NUnit.Framework;
using TaskTwig.Core;

namespace TaskTwig.Tests.Core;

[TestFixture]
[TestOf(typeof(Journal))]
public class JournalTest
{
    [Test]
    public void ConstructorTest()
    {
        Assert.That(new Journal(DateOnly.MinValue).Text, Is.EqualTo(""));
    }
    
    [TestCase("not empty", ExpectedResult = false)]
    [TestCase("", ExpectedResult = true)]
    [TestCase(null, ExpectedResult = true)]
    public bool IsEmptyTest(string text)
    {
        return new Journal(DateOnly.MinValue, text).IsEmpty();
    }

    [TestCase("1725-10-06", "2179-02-04", "not empty", "kjadlfhnioasbnelkbnlvasd")]
    [TestCase("1920-10-04", "2024-12-25", "", "12798659812347895742")]
    [TestCase("2445-01-23", "2902-12-01", null, "not empty")]
    [TestCase("2457-03-06", "2041-05-03", "kjadlfhnioasbnelkbnlvasd", "")]
    [TestCase("2619-08-10", "1721-06-28", "12798659812347895742", null)]
    public void HashTest(string date1, string date2, string text1, string text2)
    {
        var hasher = new XxHash3(TestContext.CurrentContext.Random.NextLong());
        var journalDate1 = DateOnly.Parse(date1, CultureInfo.InvariantCulture);
        var journalDate2 = DateOnly.Parse(date2, CultureInfo.InvariantCulture);
        
        var journal1 = new Journal(journalDate1, text1);
        var journal2 = new Journal(journalDate2, text2);
        
        var journal1Hash = journal1.GetHash(hasher);
        var journal2Hash = journal2.GetHash(hasher);
        
        Assert.That(journal1Hash, Is.Not.EqualTo(journal2Hash));

        journal1.Text = text2;
        Assert.That(journal1.GetHash(hasher), Is.Not.EqualTo(journal1Hash));
        
        journal2.Text = text1;
        Assert.That(journal2.GetHash(hasher), Is.Not.EqualTo(journal2Hash));
    }
    

    [TestCase("")]
    [TestCase(null)]
    public void EmptyHashTest(string text)
    {
        var hasher = new XxHash3(TestContext.CurrentContext.Random.NextLong());
        var journal = new Journal(DateOnly.MinValue, text);
        var preHash = hasher.GetCurrentHash();
        
        Assert.That(journal.GetHash(hasher), Is.EqualTo(preHash));
    }
}