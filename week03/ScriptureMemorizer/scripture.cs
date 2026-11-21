using System;
using System.Collections.Generic;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _random;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();
        _random = new Random();

        string[] wordArray = text.Split(' ');

        foreach (string word in wordArray)
        {
            Word newWord = new Word(word);
            _words.Add(newWord);
        }
    }

    public void HideRandomWords(int numberToHide)
    {
        int hiddenCount = 0;

        while (hiddenCount < numberToHide && !IsCompletelyHidden())
        {
            int randomIndex = _random.Next(_words.Count);

            Word selectedWord = _words[randomIndex];

            if (!selectedWord.IsHidden())
            {
                selectedWord.Hide();
                hiddenCount++;
            }
        }
    }

    public string GetDisplayText()
    {
        string displayText = _reference.GetDisplayText() + " ";

        foreach (Word word in _words)
        {
            displayText += word.GetDisplayText() + " ";
        }

        return displayText;
    }

    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }

        return true;
    }
}

/*
Notes for self:
Scripture class = manages the entire scripture.
It has 3 variables:
_reference = stores the Reference object
_words = stores all the Word objects
_random = generates random numbers

------------------------------------------
Constructor
Example:

Scripture scripture = new Scripture(
    reference,
    "For God so loved the world"
);

The constructor receives:

reference = John 3:16
text = "For God so loved the world"

Step 1: create an empty list
_words = new List<Word>();

Step 2: split the sentence
string[] wordArray = text.Split(' ');
The text:
"For God so loved the world"
Split at each space.
For | God | so | loved | the | world
Each piece becomes a thing in the array.

Step 3: foreach (does this for each string word in wordArray
ROUND 1:
word = "For"
Word newWord = new Word(word);
Creates:
Word object containing "For"
_words.Add(newWord);
Adds it to the list.

ROUND 2:
word = "God"
Creates a Word object containing "God".
Adds it to the list.

This repeats until every word has been added.
*/