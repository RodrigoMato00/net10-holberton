namespace Fundamentos;

static class StringCompressionSolution
{
	public static string Compress(string text)
	{
		if(string.IsNullOrEmpty(text))
		{
			return text;
		}

		string result = "";
		char currentChar = text[0];
		int count = 1;

		for (int i = 1; i < text.Length; i++)
		{
			if (text[i] == currentChar)
			{
				count++;
			}
			else
			{
				result += currentChar;
				if(count > 1)
				{
					result += count;
				}
				currentChar = text[i];
				count = 1;
			}
		}
		result += currentChar;
		if(count > 1)
		{
			result += count;
		}
		return result;
	}
}