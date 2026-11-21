public class Reference
{
    private string _book;
    private int _chapter;
    private int _verse;
    private int _endVerse;

    // Constructor for a single verse
    public Reference(string book, int chapter, int verse)
    {
        _book = book;
        _chapter = chapter;
        _verse = verse;
        _endVerse = verse;
    }

    // Constructor for multiple verses
    public Reference(string book, int chapter, int verse, int endVerse)
    {
        _book = book;
        _chapter = chapter;
        _verse = verse;
        _endVerse = endVerse;
    }

    public string GetDisplayText()
    {
        if (_verse == _endVerse)
        {
            return $"{_book} {_chapter}:{_verse}";
        }
        else
        {
            return $"{_book} {_chapter}:{_verse}-{_endVerse}";
        }
    }
}

/*
Note to Self:
Reference class = stores the location of a scripture.
It stores:

_book     = name of the book
_chapter  = chapter number
_verse    = starting verse
_endVerse = ending verse

Example:
Reference reference = new Reference("John", 3, 16);

The constructor receives:
book    = "John"
chapter = 3
verse   = 16

It stores:
_book = "John"
_chapter = 3
_verse = 16
_endVerse = 16

Example 2:
Reference reference = new Reference("Proverbs", 3, 5, 6);

The constructor receives:
book     = "Proverbs"
chapter  = 3
verse   = 5
endVerse = 6

It stores:
_book = "Proverbs"
_chapter = 3
_verse = 5
_endVerse = 6

__________________________________________
GetDisplayText()
This method puts all the information together.

Example 1:
_book = "John"
_chapter = 3
_verse = 16
_endVerse = 16

Because 16 == 16, the IF statement is true.

DISPLAY:
John 3:16

------------------------------------------

Example 2:
_book = "Proverbs"
_chapter = 3
_verse = 5
_endVerse = 6

Because 5 != 6, the IF statement is false.
The ELSE runs.

DISPLAY:
Proverbs 3:5-6
*/