public class Word
{
    private string _text;
    private bool _isHidden;
    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    public void Hide()
    {
        _isHidden = true;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    public string GetDisplayText()
    {
        if (_isHidden)
        {
            string hiddenText = "";

            foreach (char letter in _text)
            {
            if (char.IsLetter(letter))
            {
                hiddenText += "_";
            }
            else
            {
                hiddenText += letter;
            }
            }

            return hiddenText;
        }
        else
        {
            return _text;
        }
    }
}

/*
Notes to self:
Word class is the blueprint for one word. 

For example if the scripture contains "For God so loved the world"
The program will create separate Word objects
Word 1 = "For"
Word 2 = "God"
Word 3 = "so"
Word 4 = "loved"
Word 5 = "the"
Word 6 = "world"

--------------------------------------------
Private variables and what happens
private string _text;
Stores the actual word. 

For example:
_text = "loved";

private bool _isHidden;
Stores whether the word is hidden

For example:
_isHidden = false;

false - word is visible
true = word is hidden

-------------------------------------------
Constructor

When I create a Word object:
Word myWord = new Word("loved");
The constructor will receive "loved"
It will then store:
_text = "loved";
_isHidden = false;

For example:
word: loved
Hidden???: false
display: loved

--------------------------------------------
Hide()
_isHidden = true;
Before Hide():
_text = "loved"
_isHidden = false

After Hide():
_text = "loved"
_isHidden = true
*/