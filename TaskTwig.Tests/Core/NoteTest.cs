using System.IO.Hashing;
using NUnit.Framework;
using TaskTwig.Core;

namespace TaskTwig.Tests.Core;

[TestFixture]
[TestOf(typeof(Note))]
public class NoteTest
{
    [Test]
    public void Constructor_UsesEmptyTextByDefault()
    {
        var note = new Note { Title = "Title" };

        Assert.That(note.Text, Is.Empty);
    }

    [Test]
    public void AppendHashSingle_ChangesWhenTitleOrTextChanges()
    {
        var hasher = new XxHash3(TestContext.CurrentContext.Random.NextLong());
        
        var note = new Note { Title = "Title", Text = "Text" };
        var originalHash = note.GetHash(hasher);

        note.Text = "Updated";
        Assert.That(note.GetHash(hasher), Is.Not.EqualTo(originalHash));
        
        note.Text = "Text";
        note.Title = "Different Title";
        Assert.That(note.GetHash(hasher), Is.Not.EqualTo(originalHash));
        
        note.Title = "Title";
        Assert.That(note.GetHash(hasher), Is.EqualTo(originalHash));
    }
}
