using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NetSpell.SpellChecker.Dictionary;
using NetSpell.SpellChecker.Forms;

namespace NetSpell.SpellChecker
{
	// Token: 0x02000005 RID: 5
	[ToolboxBitmap(typeof(Spelling), "Spelling.bmp")]
	public class Spelling : Component
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000033 RID: 51 RVA: 0x0000341C File Offset: 0x0000241C
		// (remove) Token: 0x06000034 RID: 52 RVA: 0x00003440 File Offset: 0x00002440
		public event Spelling.DeletedWordEventHandler DeletedWord;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000035 RID: 53 RVA: 0x00003464 File Offset: 0x00002464
		// (remove) Token: 0x06000036 RID: 54 RVA: 0x00003488 File Offset: 0x00002488
		public event Spelling.DoubledWordEventHandler DoubledWord;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000037 RID: 55 RVA: 0x000034AC File Offset: 0x000024AC
		// (remove) Token: 0x06000038 RID: 56 RVA: 0x000034D0 File Offset: 0x000024D0
		public event Spelling.EndOfTextEventHandler EndOfText;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000039 RID: 57 RVA: 0x000034F4 File Offset: 0x000024F4
		// (remove) Token: 0x0600003A RID: 58 RVA: 0x00003518 File Offset: 0x00002518
		public event Spelling.IgnoredWordEventHandler IgnoredWord;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600003B RID: 59 RVA: 0x0000353C File Offset: 0x0000253C
		// (remove) Token: 0x0600003C RID: 60 RVA: 0x00003560 File Offset: 0x00002560
		public event Spelling.MisspelledWordEventHandler MisspelledWord;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600003D RID: 61 RVA: 0x00003584 File Offset: 0x00002584
		// (remove) Token: 0x0600003E RID: 62 RVA: 0x000035A8 File Offset: 0x000025A8
		public event Spelling.ReplacedWordEventHandler ReplacedWord;

		// Token: 0x0600003F RID: 63 RVA: 0x000035CC File Offset: 0x000025CC
		protected virtual void OnDeletedWord(SpellingEventArgs e)
		{
			if (this.DeletedWord != null)
			{
				this.DeletedWord(this, e);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000035F0 File Offset: 0x000025F0
		protected virtual void OnDoubledWord(SpellingEventArgs e)
		{
			if (this.DoubledWord != null)
			{
				this.DoubledWord(this, e);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003614 File Offset: 0x00002614
		protected virtual void OnEndOfText(EventArgs e)
		{
			if (this.EndOfText != null)
			{
				this.EndOfText(this, e);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003638 File Offset: 0x00002638
		protected virtual void OnIgnoredWord(SpellingEventArgs e)
		{
			if (this.IgnoredWord != null)
			{
				this.IgnoredWord(this, e);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000365C File Offset: 0x0000265C
		protected virtual void OnMisspelledWord(SpellingEventArgs e)
		{
			if (this.MisspelledWord != null)
			{
				this.MisspelledWord(this, e);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003680 File Offset: 0x00002680
		protected virtual void OnReplacedWord(ReplaceWordEventArgs e)
		{
			if (this.ReplacedWord != null)
			{
				this.ReplacedWord(this, e);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000036A4 File Offset: 0x000026A4
		public Spelling()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000378C File Offset: 0x0000278C
		public Spelling(IContainer container)
		{
			container.Add(this);
			this.InitializeComponent();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003878 File Offset: 0x00002878
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
				if (this._suggestionForm != null)
				{
					this._suggestionForm.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000038B8 File Offset: 0x000028B8
		private void CalculateWords()
		{
			this._words = this._wordEx.Matches(this._text.ToString());
			this.MarkHtml();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000038E8 File Offset: 0x000028E8
		private bool CheckString(string characters)
		{
			if (this._ignoreAllCapsWords && !this._upperRegex.IsMatch(characters))
			{
				return false;
			}
			if (this._ignoreWordsWithDigits && this._digitRegex.IsMatch(characters))
			{
				return false;
			}
			if (!this._letterRegex.IsMatch(characters))
			{
				return false;
			}
			if (this._ignoreHtml)
			{
				int index = this._words[this.WordIndex].Index;
				foreach (object obj in this._htmlTags)
				{
					Match match = (Match)obj;
					if (index >= match.Index && index <= match.Index + match.Length - 1)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000039CC File Offset: 0x000029CC
		private void Initialize()
		{
			if (this._dictionary == null)
			{
				this._dictionary = new WordDictionary();
			}
			if (!this._dictionary.Initialized)
			{
				this._dictionary.Initialize();
			}
			if (this._suggestionForm == null && this._showDialog)
			{
				this._suggestionForm = new SuggestionForm(this);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003A20 File Offset: 0x00002A20
		private void MarkHtml()
		{
			this._htmlTags = this._htmlRegex.Matches(this._text.ToString());
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003A4C File Offset: 0x00002A4C
		private void Reset()
		{
			this._wordIndex = 0;
			this._replacementWord = "";
			this._suggestions.Clear();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003A78 File Offset: 0x00002A78
		private void BadChar(ref ArrayList tempSuggestion)
		{
			for (int i = 0; i < this.CurrentWord.Length; i++)
			{
				StringBuilder stringBuilder = new StringBuilder(this.CurrentWord);
				char[] array = this.Dictionary.TryCharacters.ToCharArray();
				for (int j = 0; j < array.Length; j++)
				{
					stringBuilder[i] = array[j];
					if (this.TestWord(stringBuilder.ToString()))
					{
						Word word = new Word();
						word.Text = stringBuilder.ToString().ToLower();
						word.EditDistance = this.EditDistance(this.CurrentWord, stringBuilder.ToString());
						tempSuggestion.Add(word);
					}
				}
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003B20 File Offset: 0x00002B20
		private void ExtraChar(ref ArrayList tempSuggestion)
		{
			if (this.CurrentWord.Length > 1)
			{
				for (int i = 0; i < this.CurrentWord.Length; i++)
				{
					StringBuilder stringBuilder = new StringBuilder(this.CurrentWord);
					stringBuilder.Remove(i, 1);
					if (this.TestWord(stringBuilder.ToString()))
					{
						Word word = new Word();
						word.Text = stringBuilder.ToString().ToLower(CultureInfo.CurrentUICulture);
						word.EditDistance = this.EditDistance(this.CurrentWord, stringBuilder.ToString());
						tempSuggestion.Add(word);
					}
				}
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003BB4 File Offset: 0x00002BB4
		private void ForgotChar(ref ArrayList tempSuggestion)
		{
			char[] array = this.Dictionary.TryCharacters.ToCharArray();
			for (int i = 0; i <= this.CurrentWord.Length; i++)
			{
				for (int j = 0; j < array.Length; j++)
				{
					StringBuilder stringBuilder = new StringBuilder(this.CurrentWord);
					stringBuilder.Insert(i, array[j]);
					if (this.TestWord(stringBuilder.ToString()))
					{
						Word word = new Word();
						word.Text = stringBuilder.ToString().ToLower();
						word.EditDistance = this.EditDistance(this.CurrentWord, stringBuilder.ToString());
						tempSuggestion.Add(word);
					}
				}
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003C5C File Offset: 0x00002C5C
		private void ReplaceChars(ref ArrayList tempSuggestion)
		{
			ArrayList replaceCharacters = this.Dictionary.ReplaceCharacters;
			for (int i = 0; i < replaceCharacters.Count; i++)
			{
				int num = ((string)replaceCharacters[i]).IndexOf(' ');
				string text = ((string)replaceCharacters[i]).Substring(0, num);
				string str = ((string)replaceCharacters[i]).Substring(num + 1);
				for (int j = this.CurrentWord.IndexOf(text); j > -1; j = this.CurrentWord.IndexOf(text, j + 1))
				{
					string text2 = this.CurrentWord.Substring(0, j);
					text2 += str;
					text2 += this.CurrentWord.Substring(j + text.Length);
					if (this.TestWord(text2))
					{
						Word word = new Word();
						word.Text = text2.ToString().ToLower();
						word.EditDistance = this.EditDistance(this.CurrentWord, text2.ToString());
						tempSuggestion.Add(word);
					}
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003D78 File Offset: 0x00002D78
		private void SwapChar(ref ArrayList tempSuggestion)
		{
			for (int i = 0; i < this.CurrentWord.Length - 1; i++)
			{
				StringBuilder stringBuilder = new StringBuilder(this.CurrentWord);
				char value = stringBuilder[i];
				stringBuilder[i] = stringBuilder[i + 1];
				stringBuilder[i + 1] = value;
				if (this.TestWord(stringBuilder.ToString()))
				{
					Word word = new Word();
					word.Text = stringBuilder.ToString().ToLower();
					word.EditDistance = this.EditDistance(this.CurrentWord, stringBuilder.ToString());
					tempSuggestion.Add(word);
				}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003E14 File Offset: 0x00002E14
		private void TwoWords(ref ArrayList tempSuggestion)
		{
			for (int i = 1; i < this.CurrentWord.Length - 1; i++)
			{
				string text = this.CurrentWord.Substring(0, i);
				string text2 = this.CurrentWord.Substring(i);
				if (this.TestWord(text) && this.TestWord(text2))
				{
					string text3 = text + " " + text2;
					Word word = new Word();
					word.Text = text3.ToString().ToLower();
					word.EditDistance = this.EditDistance(this.CurrentWord, text3.ToString());
					tempSuggestion.Add(word);
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003EB4 File Offset: 0x00002EB4
		public void DeleteWord()
		{
			if (this._words == null || this._words.Count == 0)
			{
				TraceWriter.TraceWarning("No Words to Delete");
				return;
			}
			string currentWord = this.CurrentWord;
			int wordIndex = this.WordIndex;
			int num = this._words[wordIndex].Index;
			int num2 = this._words[wordIndex].Length;
			if (num == 0 && num + num2 < this._text.Length && this._text[num + num2] == ' ')
			{
				num2++;
			}
			else if (num > 0 && num + num2 < this._text.Length && this._text[num - 1] == ' ' && this._text[num + num2] == ' ')
			{
				num2++;
			}
			else if (num > 0 && num + num2 < this._text.Length && this._text[num - 1] == ' ' && char.IsPunctuation(this._text[num + num2]))
			{
				num--;
				num2++;
			}
			else if (num > 0 && num + num2 == this._text.Length && this._text[num - 1] == ' ')
			{
				num--;
				num2++;
			}
			string word = this._text.ToString(num, num2);
			this._text.Remove(num, num2);
			this.CalculateWords();
			this.OnDeletedWord(new SpellingEventArgs(word, wordIndex, num));
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004024 File Offset: 0x00003024
		public int EditDistance(string source, string target, bool positionPriority)
		{
			Array array = Array.CreateInstance(typeof(int), source.Length + 1, target.Length + 1);
			array.SetValue(0, 0, 0);
			for (int i = 1; i <= target.Length; i++)
			{
				int num = (int)array.GetValue(0, i - 1);
				array.SetValue(num + 1, 0, i);
			}
			for (int j = 1; j <= source.Length; j++)
			{
				int num2 = (int)array.GetValue(j - 1, 0);
				array.SetValue(num2 + 1, j, 0);
				for (int k = 1; k <= target.Length; k++)
				{
					int num3 = (int)array.GetValue(j - 1, k - 1);
					if (source.Substring(j - 1, 1) != target.Substring(k - 1, 1))
					{
						num3++;
					}
					int num4 = (int)array.GetValue(j - 1, k);
					int num5 = (int)array.GetValue(j, k - 1);
					int val = Math.Min(num4 + 1, num5 + 1);
					array.SetValue(Math.Min(num3, val), j, k);
				}
			}
			int num6 = (int)array.GetValue(source.Length, target.Length);
			if (positionPriority)
			{
				if (source[0] != target[0])
				{
					num6++;
				}
				if (source[source.Length - 1] != target[target.Length - 1])
				{
					num6++;
				}
			}
			return num6;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000041C4 File Offset: 0x000031C4
		public int EditDistance(string source, string target)
		{
			return this.EditDistance(source, target, true);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000041DC File Offset: 0x000031DC
		public int GetWordIndexFromTextIndex(int textIndex)
		{
			if (this._words == null || this._words.Count == 0 || textIndex < 1)
			{
				TraceWriter.TraceWarning("No words to get text index from.");
				return 0;
			}
			if (this._words.Count == 1)
			{
				return 0;
			}
			int i = 0;
			int num = this._words.Count - 1;
			while (i <= num)
			{
				int num2 = (i + num) / 2;
				int index = this._words[num2].Index;
				int num3 = this._words[num2].Index + this._words[num2].Length - 1;
				if (num2 + 1 < this._words.Count)
				{
					num3 = this._words[num2 + 1].Index - 1;
				}
				if (textIndex < index)
				{
					num = num2 - 1;
				}
				else if (textIndex > num3)
				{
					i = num2 + 1;
				}
				else if (index <= textIndex && textIndex <= num3)
				{
					return num2;
				}
			}
			return this._words.Count - 1;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000042D0 File Offset: 0x000032D0
		public void IgnoreAllWord()
		{
			if (this.CurrentWord.Length == 0)
			{
				TraceWriter.TraceWarning("No current word");
				return;
			}
			this._ignoreList.Add(this.CurrentWord);
			this.IgnoreWord();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004310 File Offset: 0x00003310
		public void IgnoreWord()
		{
			if (this._words == null || this._words.Count == 0 || this.CurrentWord.Length == 0)
			{
				TraceWriter.TraceWarning("No text or current word");
				return;
			}
			this.OnIgnoredWord(new SpellingEventArgs(this.CurrentWord, this.WordIndex, this._words[this.WordIndex].Index));
			this._wordIndex++;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004388 File Offset: 0x00003388
		public void ReplaceAllWord()
		{
			if (this.CurrentWord.Length == 0)
			{
				TraceWriter.TraceWarning("No current word");
				return;
			}
			if (!this._replaceList.ContainsKey(this.CurrentWord) && this._replacementWord.Length > 0)
			{
				this._replaceList.Add(this.CurrentWord, this._replacementWord);
			}
			this.ReplaceWord();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000043EC File Offset: 0x000033EC
		public void ReplaceAllWord(string replacementWord)
		{
			this.ReplacementWord = replacementWord;
			this.ReplaceAllWord();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004408 File Offset: 0x00003408
		public void ReplaceWord()
		{
			if (this._words == null || this._words.Count == 0 || this.CurrentWord.Length == 0)
			{
				TraceWriter.TraceWarning("No text or current word");
				return;
			}
			if (this._replacementWord.Length == 0)
			{
				this.DeleteWord();
				return;
			}
			string currentWord = this.CurrentWord;
			int wordIndex = this.WordIndex;
			int index = this._words[wordIndex].Index;
			int length = this._words[wordIndex].Length;
			this._text.Remove(index, length);
			if (char.IsUpper(this._words[wordIndex].ToString(), 0))
			{
				this._replacementWord = this._replacementWord.Substring(0, 1).ToUpper(CultureInfo.CurrentUICulture) + this._replacementWord.Substring(1);
			}
			this._text.Insert(index, this._replacementWord);
			this.CalculateWords();
			this.OnReplacedWord(new ReplaceWordEventArgs(this._replacementWord, currentWord, wordIndex, index));
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000450C File Offset: 0x0000350C
		public void ReplaceWord(string replacementWord)
		{
			this.ReplacementWord = replacementWord;
			this.ReplaceWord();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004528 File Offset: 0x00003528
		public bool SpellCheck()
		{
			return this.SpellCheck(this._wordIndex, this.WordCount - 1);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000454C File Offset: 0x0000354C
		public bool SpellCheck(int startWordIndex)
		{
			this._wordIndex = startWordIndex;
			return this.SpellCheck();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004568 File Offset: 0x00003568
		public bool SpellCheck(int startWordIndex, int endWordIndex)
		{
			if (startWordIndex > endWordIndex || this._words == null || this._words.Count == 0)
			{
				this.OnEndOfText(EventArgs.Empty);
				return false;
			}
			this.Initialize();
			bool flag = false;
			for (int i = startWordIndex; i <= endWordIndex; i++)
			{
				this._wordIndex = i;
				string currentWord = this.CurrentWord;
				if (this.CheckString(currentWord))
				{
					if (!this.TestWord(currentWord))
					{
						if (this._replaceList.ContainsKey(currentWord))
						{
							this.ReplacementWord = this._replaceList[currentWord].ToString();
							this.ReplaceWord();
						}
						else if (!this._ignoreList.Contains(currentWord))
						{
							flag = true;
							this.OnMisspelledWord(new SpellingEventArgs(currentWord, i, this._words[i].Index));
							break;
						}
					}
					else if (i > 0 && this._words[i - 1].Value.ToString() == currentWord && this._words[i - 1].Index + this._words[i - 1].Length + 1 == this._words[i].Index)
					{
						flag = true;
						this.OnDoubledWord(new SpellingEventArgs(currentWord, i, this._words[i].Index));
						break;
					}
				}
			}
			if (this._wordIndex >= this._words.Count - 1 && !flag)
			{
				this.OnEndOfText(EventArgs.Empty);
			}
			return flag;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000046EC File Offset: 0x000036EC
		public bool SpellCheck(string text)
		{
			this.Text = text;
			return this.SpellCheck();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004708 File Offset: 0x00003708
		public bool SpellCheck(string text, int startWordIndex)
		{
			this.WordIndex = startWordIndex;
			this.Text = text;
			return this.SpellCheck();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000472C File Offset: 0x0000372C
		public void Suggest(string word)
		{
			this.Text = word;
			if (!this.TestWord(word))
			{
				this.Suggest();
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004750 File Offset: 0x00003750
		public void Suggest()
		{
			if (this.CurrentWord.Length == 0)
			{
				TraceWriter.TraceWarning("No current word");
				return;
			}
			this.Initialize();
			ArrayList arrayList = new ArrayList();
			if ((this._suggestionMode == Spelling.SuggestionEnum.PhoneticNearMiss || this._suggestionMode == Spelling.SuggestionEnum.Phonetic) && this._dictionary.PhoneticRules.Count > 0)
			{
				Hashtable hashtable = new Hashtable();
				foreach (object obj in this._dictionary.PossibleBaseWords)
				{
					string word = (string)obj;
					string text = this._dictionary.PhoneticCode(word);
					if (text.Length > 0 && !hashtable.ContainsKey(text))
					{
						hashtable.Add(text, text);
					}
				}
				if (hashtable.Count > 0)
				{
					foreach (object obj2 in this._dictionary.BaseWords.Values)
					{
						Word word2 = (Word)obj2;
						if (hashtable.ContainsKey(word2.PhoneticCode))
						{
							ArrayList arrayList2 = this._dictionary.ExpandWord(word2);
							foreach (object obj3 in arrayList2)
							{
								string text2 = (string)obj3;
								Word word3 = new Word();
								word3.Text = text2;
								word3.EditDistance = this.EditDistance(this.CurrentWord, text2);
								arrayList.Add(word3);
							}
						}
					}
				}
				TraceWriter.TraceVerbose("Suggestiongs Found with Phonetic Stratagy: {0}", new object[]
				{
					arrayList.Count
				});
			}
			if (this._suggestionMode == Spelling.SuggestionEnum.PhoneticNearMiss || this._suggestionMode == Spelling.SuggestionEnum.NearMiss)
			{
				this.ReplaceChars(ref arrayList);
				this.BadChar(ref arrayList);
				this.ExtraChar(ref arrayList);
				this.ForgotChar(ref arrayList);
				this.TwoWords(ref arrayList);
				this.SwapChar(ref arrayList);
			}
			TraceWriter.TraceVerbose("Total Suggestiongs Found: {0}", new object[]
			{
				arrayList.Count
			});
			arrayList.Sort();
			this._suggestions.Clear();
			for (int i = 0; i < arrayList.Count; i++)
			{
				string text3 = ((Word)arrayList[i]).Text;
				if (!this._suggestions.Contains(text3))
				{
					this._suggestions.Add(text3);
				}
				if (this._suggestions.Count >= this._maxSuggestions && this._maxSuggestions > 0)
				{
					return;
				}
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004A40 File Offset: 0x00003A40
		public bool TestWord(string word)
		{
			this.Initialize();
			TraceWriter.TraceVerbose("Testing Word: {0}", new object[]
			{
				word
			});
			return this.Dictionary.Contains(word) || this.Dictionary.Contains(word.ToLower());
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00004A90 File Offset: 0x00003A90
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00004AA4 File Offset: 0x00003AA4
		[Browsable(true)]
		[Category("Options")]
		[Description("Display the 'Spell Check Complete' alert.")]
		[DefaultValue(true)]
		public bool AlertComplete
		{
			get
			{
				return this._alertComplete;
			}
			set
			{
				this._alertComplete = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00004AB8 File Offset: 0x00003AB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string CurrentWord
		{
			get
			{
				if (this._words == null || this._words.Count == 0)
				{
					return string.Empty;
				}
				return this._words[this.WordIndex].Value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004AF8 File Offset: 0x00003AF8
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00004B28 File Offset: 0x00003B28
		[Browsable(true)]
		[Category("Dictionary")]
		[Description("The WordDictionary object to use when spell checking")]
		public WordDictionary Dictionary
		{
			get
			{
				if (!base.DesignMode && this._dictionary == null)
				{
					this._dictionary = new WordDictionary();
				}
				return this._dictionary;
			}
			set
			{
				if (value != null)
				{
					this._dictionary = value;
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00004B40 File Offset: 0x00003B40
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00004B54 File Offset: 0x00003B54
		[DefaultValue(true)]
		[Category("Options")]
		[Description("Ignore words with all capital letters when spell checking")]
		public bool IgnoreAllCapsWords
		{
			get
			{
				return this._ignoreAllCapsWords;
			}
			set
			{
				this._ignoreAllCapsWords = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00004B68 File Offset: 0x00003B68
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00004B7C File Offset: 0x00003B7C
		[Category("Options")]
		[DefaultValue(true)]
		[Description("Ignore html tags when spell checking")]
		public bool IgnoreHtml
		{
			get
			{
				return this._ignoreHtml;
			}
			set
			{
				this._ignoreHtml = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00004B90 File Offset: 0x00003B90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ArrayList IgnoreList
		{
			get
			{
				return this._ignoreList;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00004BA4 File Offset: 0x00003BA4
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00004BB8 File Offset: 0x00003BB8
		[DefaultValue(false)]
		[Description("Ignore words with digits when spell checking")]
		[Category("Options")]
		public bool IgnoreWordsWithDigits
		{
			get
			{
				return this._ignoreWordsWithDigits;
			}
			set
			{
				this._ignoreWordsWithDigits = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004BCC File Offset: 0x00003BCC
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00004BE0 File Offset: 0x00003BE0
		[DefaultValue(25)]
		[Category("Options")]
		[Description("The maximum number of suggestions to generate")]
		public int MaxSuggestions
		{
			get
			{
				return this._maxSuggestions;
			}
			set
			{
				this._maxSuggestions = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004BF4 File Offset: 0x00003BF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Hashtable ReplaceList
		{
			get
			{
				return this._replaceList;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00004C08 File Offset: 0x00003C08
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00004C1C File Offset: 0x00003C1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ReplacementWord
		{
			get
			{
				return this._replacementWord;
			}
			set
			{
				this._replacementWord = value.Trim();
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004C38 File Offset: 0x00003C38
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00004C4C File Offset: 0x00003C4C
		[Category("Options")]
		[DefaultValue(true)]
		[Description("Determines if the spell checker should use its internal dialogs")]
		public bool ShowDialog
		{
			get
			{
				return this._showDialog;
			}
			set
			{
				this._showDialog = value;
				if (this._showDialog && this._suggestionForm != null)
				{
					this._suggestionForm.AttachEvents();
					return;
				}
				if (this._suggestionForm != null)
				{
					this._suggestionForm.DetachEvents();
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004C90 File Offset: 0x00003C90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public SuggestionForm SuggestionForm
		{
			get
			{
				if (this._suggestionForm == null)
				{
					this._suggestionForm = new SuggestionForm(this);
				}
				return this._suggestionForm;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004CB8 File Offset: 0x00003CB8
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00004CCC File Offset: 0x00003CCC
		[Category("Options")]
		[DefaultValue(Spelling.SuggestionEnum.PhoneticNearMiss)]
		[Description("The suggestion strategy to use when generating suggestions")]
		public Spelling.SuggestionEnum SuggestionMode
		{
			get
			{
				return this._suggestionMode;
			}
			set
			{
				this._suggestionMode = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004CE0 File Offset: 0x00003CE0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ArrayList Suggestions
		{
			get
			{
				return this._suggestions;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004CF4 File Offset: 0x00003CF4
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00004D0C File Offset: 0x00003D0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string Text
		{
			get
			{
				return this._text.ToString();
			}
			set
			{
				this._text = new StringBuilder(value);
				this.CalculateWords();
				this.Reset();
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00004D34 File Offset: 0x00003D34
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int TextIndex
		{
			get
			{
				if (this._words == null || this._words.Count == 0)
				{
					return 0;
				}
				return this._words[this.WordIndex].Index;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00004D70 File Offset: 0x00003D70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int WordCount
		{
			get
			{
				if (this._words == null)
				{
					return 0;
				}
				return this._words.Count;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00004D94 File Offset: 0x00003D94
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00004DC4 File Offset: 0x00003DC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int WordIndex
		{
			get
			{
				if (this._words == null)
				{
					return 0;
				}
				return Math.Max(0, Math.Min(this._wordIndex, this.WordCount - 1));
			}
			set
			{
				this._wordIndex = value;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004DD8 File Offset: 0x00003DD8
		private void InitializeComponent()
		{
			this.components = new Container();
		}

		// Token: 0x04000016 RID: 22
		private Regex _digitRegex = new Regex("^\\d", RegexOptions.Compiled);

		// Token: 0x04000017 RID: 23
		private Regex _htmlRegex = new Regex("</[c-g\\d]+>|</[i-o\\d]+>|</[a\\d]+>|</[q-z\\d]+>|<[cg]+[^>]*>|<[i-o]+[^>]*>|<[q-z]+[^>]*>|<[a]+[^>]*>|<(\\[^\\]*\\|'[^']*'|[^'\\>])*>", RegexOptions.None);

		// Token: 0x04000018 RID: 24
		private MatchCollection _htmlTags;

		// Token: 0x04000019 RID: 25
		private Regex _letterRegex = new Regex("\\D", RegexOptions.Compiled);

		// Token: 0x0400001A RID: 26
		private Regex _upperRegex = new Regex("[^A-Z]", RegexOptions.Compiled);

		// Token: 0x0400001B RID: 27
		private Regex _wordEx = new Regex("\\b[A-Za-z0-9_'À-ÿ]+\\b", RegexOptions.Compiled);

		// Token: 0x0400001C RID: 28
		private MatchCollection _words;

		// Token: 0x0400001D RID: 29
		private Container components = null;

		// Token: 0x04000024 RID: 36
		private bool _alertComplete = true;

		// Token: 0x04000025 RID: 37
		private WordDictionary _dictionary;

		// Token: 0x04000026 RID: 38
		private bool _ignoreAllCapsWords = true;

		// Token: 0x04000027 RID: 39
		private bool _ignoreHtml = true;

		// Token: 0x04000028 RID: 40
		private ArrayList _ignoreList = new ArrayList();

		// Token: 0x04000029 RID: 41
		private bool _ignoreWordsWithDigits = false;

		// Token: 0x0400002A RID: 42
		private int _maxSuggestions = 25;

		// Token: 0x0400002B RID: 43
		private Hashtable _replaceList = new Hashtable();

		// Token: 0x0400002C RID: 44
		private string _replacementWord = "";

		// Token: 0x0400002D RID: 45
		private bool _showDialog = true;

		// Token: 0x0400002E RID: 46
		private SuggestionForm _suggestionForm;

		// Token: 0x0400002F RID: 47
		private Spelling.SuggestionEnum _suggestionMode = Spelling.SuggestionEnum.PhoneticNearMiss;

		// Token: 0x04000030 RID: 48
		private ArrayList _suggestions = new ArrayList();

		// Token: 0x04000031 RID: 49
		private StringBuilder _text = new StringBuilder();

		// Token: 0x04000032 RID: 50
		private int _wordIndex = 0;

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000084 RID: 132
		public delegate void DeletedWordEventHandler(object sender, SpellingEventArgs e);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000088 RID: 136
		public delegate void DoubledWordEventHandler(object sender, SpellingEventArgs e);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x0600008C RID: 140
		public delegate void EndOfTextEventHandler(object sender, EventArgs e);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000090 RID: 144
		public delegate void IgnoredWordEventHandler(object sender, SpellingEventArgs e);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000094 RID: 148
		public delegate void MisspelledWordEventHandler(object sender, SpellingEventArgs e);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000098 RID: 152
		public delegate void ReplacedWordEventHandler(object sender, ReplaceWordEventArgs e);

		// Token: 0x0200000C RID: 12
		public enum SuggestionEnum
		{
			// Token: 0x04000034 RID: 52
			PhoneticNearMiss,
			// Token: 0x04000035 RID: 53
			Phonetic,
			// Token: 0x04000036 RID: 54
			NearMiss
		}
	}
}
