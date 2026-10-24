namespace Fundamentos;

static class VowelCounterSolution
{
	public static int CountVowels(string text)
	{
		int count = 0;
		string vowels = "aeiouAEIOU";

		foreach (char character in text)
		{
			if(vowels.Contains(character))
			{
				count++;
			}
		}
		return count;
	}
}