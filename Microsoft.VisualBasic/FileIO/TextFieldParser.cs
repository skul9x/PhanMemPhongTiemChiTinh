using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.FileIO
{
	/// <summary>
	///               Provides methods and properties for parsing structured text files.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200003E RID: 62
	public class TextFieldParser : IDisposable
	{
		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="path">String. The complete path of the file to be parsed.
		///           </param>
		// Token: 0x0600022A RID: 554 RVA: 0x0000AB3C File Offset: 0x00009B3C
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(string path)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			this.InitializeFromPath(path, Encoding.UTF8, true);
		}

		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="path">String. The complete path of the file to be parsed.
		///           </param>
		/// <param name="defaultEncoding">
		///   <see cref="T:System.Text.Encoding" />. The character encoding to use if encoding is not determined from file. Default is <see cref="P:System.Text.Encoding.UTF8" />.
		///           </param>
		// Token: 0x0600022B RID: 555 RVA: 0x0000ACC8 File Offset: 0x00009CC8
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(string path, Encoding defaultEncoding)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			this.InitializeFromPath(path, defaultEncoding, true);
		}

		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="path">String. The complete path of the file to be parsed.
		///           </param>
		/// <param name="defaultEncoding">
		///   <see cref="T:System.Text.Encoding" />. The character encoding to use if encoding is not determined from file. Default is <see cref="P:System.Text.Encoding.UTF8" />.
		///           </param>
		/// <param name="detectEncoding">Boolean. Indicates whether to look for byte order marks at the beginning of the file. Default is True.
		///           </param>
		// Token: 0x0600022C RID: 556 RVA: 0x0000AE50 File Offset: 0x00009E50
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(string path, Encoding defaultEncoding, bool detectEncoding)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			this.InitializeFromPath(path, defaultEncoding, detectEncoding);
		}

		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="stream">
		///   <see cref="T:System.IO.Stream" />. The stream to be parsed.
		///           </param>
		// Token: 0x0600022D RID: 557 RVA: 0x0000AFD8 File Offset: 0x00009FD8
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(Stream stream)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			this.InitializeFromStream(stream, Encoding.UTF8, true);
		}

		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="stream">
		///   <see cref="T:System.IO.Stream" />. The stream to be parsed.
		///           </param>
		/// <param name="defaultEncoding">
		///   <see cref="T:System.Text.Encoding" />. The character encoding to use if encoding is not determined from file. Default is <see cref="P:System.Text.Encoding.UTF8" />.
		///           </param>
		// Token: 0x0600022E RID: 558 RVA: 0x0000B164 File Offset: 0x0000A164
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(Stream stream, Encoding defaultEncoding)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			this.InitializeFromStream(stream, defaultEncoding, true);
		}

		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="stream">
		///   <see cref="T:System.IO.Stream" />. The stream to be parsed.
		///           </param>
		/// <param name="defaultEncoding">
		///   <see cref="T:System.Text.Encoding" />. The character encoding to use if encoding is not determined from file. Default is <see cref="P:System.Text.Encoding.UTF8" />.
		///           </param>
		/// <param name="detectEncoding">Boolean. Indicates whether to look for byte order marks at the beginning of the file. Default is True.
		///           </param>
		// Token: 0x0600022F RID: 559 RVA: 0x0000B2EC File Offset: 0x0000A2EC
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(Stream stream, Encoding defaultEncoding, bool detectEncoding)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			this.InitializeFromStream(stream, defaultEncoding, detectEncoding);
		}

		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="stream">
		///   <see cref="T:System.IO.Stream" />. The stream to be parsed.
		///           </param>
		/// <param name="defaultEncoding">
		///   <see cref="T:System.Text.Encoding" />. The character encoding to use if encoding is not determined from file. Default is <see cref="P:System.Text.Encoding.UTF8" />.
		///           </param>
		/// <param name="detectEncoding">Boolean. Indicates whether to look for byte order marks at the beginning of the file. Default is True.
		///           </param>
		/// <param name="leaveOpen">Boolean. Indicates whether to leave <paramref name="stream" /> open when the TextFieldParser object is closed. Default is False.
		///           </param>
		// Token: 0x06000230 RID: 560 RVA: 0x0000B474 File Offset: 0x0000A474
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(Stream stream, Encoding defaultEncoding, bool detectEncoding, bool leaveOpen)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			this.m_LeaveOpen = leaveOpen;
			this.InitializeFromStream(stream, defaultEncoding, detectEncoding);
		}

		/// <summary>
		///               Initializes a new instance of the TextFieldParser class.
		///           </summary>
		/// <param name="reader">
		///   <see cref="T:System.IO.TextReader" />. The <see cref="T:System.IO.TextReader" /> stream to be parsed. 
		///           </param>
		// Token: 0x06000231 RID: 561 RVA: 0x0000B604 File Offset: 0x0000A604
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public TextFieldParser(TextReader reader)
		{
			this.m_CommentTokens = new string[0];
			this.m_LineNumber = 1L;
			this.m_EndOfData = false;
			this.m_ErrorLine = "";
			this.m_ErrorLineNumber = -1L;
			this.m_TextFieldType = FieldType.Delimited;
			this.m_WhitespaceCodes = new int[]
			{
				9,
				11,
				12,
				32,
				133,
				160,
				5760,
				8192,
				8193,
				8194,
				8195,
				8196,
				8197,
				8198,
				8199,
				8200,
				8201,
				8202,
				8203,
				8232,
				8233,
				12288,
				65279
			};
			this.m_WhiteSpaceRegEx = new Regex("\\s", RegexOptions.CultureInvariant);
			this.m_TrimWhiteSpace = true;
			this.m_Position = 0;
			this.m_PeekPosition = 0;
			this.m_CharsRead = 0;
			this.m_NeedPropertyCheck = true;
			this.m_Buffer = new char[4096];
			this.m_HasFieldsEnclosedInQuotes = true;
			this.m_MaxLineSize = 10000000;
			this.m_MaxBufferSize = 10000000;
			this.m_LeaveOpen = false;
			if (reader == null)
			{
				throw ExceptionUtils.GetArgumentNullException("reader");
			}
			this.m_Reader = reader;
			this.ReadToBuffer();
		}

		/// <summary>
		///               Defines comment tokens. A comment token is a string that, when placed at the beginning of a line, indicates that the line is a comment and should be ignored by the parser.
		///           </summary>
		/// <returns>String ().
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000B7A0 File Offset: 0x0000A7A0
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000B7B4 File Offset: 0x0000A7B4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public string[] CommentTokens
		{
			get
			{
				return this.m_CommentTokens;
			}
			set
			{
				this.CheckCommentTokensForWhitespace(value);
				this.m_CommentTokens = value;
				this.m_NeedPropertyCheck = true;
			}
		}

		/// <summary>
		///               Returns True if there are no non-blank, non-comment lines between the current cursor position and the end of the file.
		///           </summary>
		/// <returns>Boolean.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000B7CC File Offset: 0x0000A7CC
		public bool EndOfData
		{
			get
			{
				if (this.m_EndOfData)
				{
					return this.m_EndOfData;
				}
				if (this.m_Reader == null | this.m_Buffer == null)
				{
					this.m_EndOfData = true;
					return true;
				}
				if (this.PeekNextDataLine() != null)
				{
					return false;
				}
				this.m_EndOfData = true;
				return true;
			}
		}

		/// <summary>
		///               Returns the current line number, or returns -1 if no more characters are available in the stream.
		///           </summary>
		/// <returns>Integer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000B818 File Offset: 0x0000A818
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public long LineNumber
		{
			get
			{
				if (this.m_LineNumber != -1L && (this.m_Reader.Peek() == -1 & this.m_Position == this.m_CharsRead))
				{
					this.CloseReader();
				}
				return this.m_LineNumber;
			}
		}

		/// <summary>
		///               Returns the line that caused the most recent <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> exception.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000B85C File Offset: 0x0000A85C
		public string ErrorLine
		{
			get
			{
				return this.m_ErrorLine;
			}
		}

		/// <summary>
		///               Returns the number of the line that caused the most recent <see cref="T:Microsoft.VisualBasic.FileIO.MalformedLineException" /> exception.
		///           </summary>
		/// <returns>Long.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000B870 File Offset: 0x0000A870
		public long ErrorLineNumber
		{
			get
			{
				return this.m_ErrorLineNumber;
			}
		}

		/// <summary>
		///               Indicates whether the file to be parsed is delimited or fixed-width.
		///           </summary>
		/// <returns>
		///   <see cref="P:Microsoft.VisualBasic.FileIO.TextFieldParser.TextFieldType" />.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000B884 File Offset: 0x0000A884
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000B898 File Offset: 0x0000A898
		public FieldType TextFieldType
		{
			get
			{
				return this.m_TextFieldType;
			}
			set
			{
				this.ValidateFieldTypeEnumValue(value, "value");
				this.m_TextFieldType = value;
				this.m_NeedPropertyCheck = true;
			}
		}

		/// <summary>
		///               Denotes the width of each column in the text file being parsed.
		///           </summary>
		/// <returns>Integer ().
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000B8B4 File Offset: 0x0000A8B4
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000B8C8 File Offset: 0x0000A8C8
		public int[] FieldWidths
		{
			get
			{
				return this.m_FieldWidths;
			}
			set
			{
				if (value != null)
				{
					this.ValidateFieldWidthsOnInput(value);
					this.m_FieldWidthsCopy = (int[])value.Clone();
				}
				else
				{
					this.m_FieldWidthsCopy = null;
				}
				this.m_FieldWidths = value;
				this.m_NeedPropertyCheck = true;
			}
		}

		/// <summary>
		///               Defines the delimiters for a text file. 
		///           </summary>
		/// <returns>String ().
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000B8FC File Offset: 0x0000A8FC
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000B910 File Offset: 0x0000A910
		public string[] Delimiters
		{
			get
			{
				return this.m_Delimiters;
			}
			set
			{
				if (value != null)
				{
					this.ValidateDelimiters(value);
					this.m_DelimitersCopy = (string[])value.Clone();
				}
				else
				{
					this.m_DelimitersCopy = null;
				}
				this.m_Delimiters = value;
				this.m_NeedPropertyCheck = true;
				this.m_BeginQuotesRegex = null;
			}
		}

		/// <summary>
		///               Sets the delimiters for the reader to the specified values, and sets the field type to Delimited.
		///           </summary>
		/// <param name="delimiters">
		///               Array of type String. 
		///           </param>
		// Token: 0x0600023E RID: 574 RVA: 0x0000B94C File Offset: 0x0000A94C
		public void SetDelimiters(params string[] delimiters)
		{
			this.Delimiters = delimiters;
		}

		/// <summary>
		///               Sets the delimiters for the reader to the specified values.
		///           </summary>
		/// <param name="fieldWidths">
		///               Array of Integer. 
		///           </param>
		// Token: 0x0600023F RID: 575 RVA: 0x0000B958 File Offset: 0x0000A958
		public void SetFieldWidths(params int[] fieldWidths)
		{
			this.FieldWidths = fieldWidths;
		}

		/// <summary>
		///               Indicates whether leading and trailing white space should be trimmed from field values.
		///           </summary>
		/// <returns>Boolean.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000B964 File Offset: 0x0000A964
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000B978 File Offset: 0x0000A978
		public bool TrimWhiteSpace
		{
			get
			{
				return this.m_TrimWhiteSpace;
			}
			set
			{
				this.m_TrimWhiteSpace = value;
			}
		}

		/// <summary>
		///               Returns the current line as a string and advances the cursor to the next line.
		///           </summary>
		/// <returns>String</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000242 RID: 578 RVA: 0x0000B984 File Offset: 0x0000A984
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public string ReadLine()
		{
			if (this.m_Reader == null | this.m_Buffer == null)
			{
				return null;
			}
			TextFieldParser.ChangeBufferFunction changeBuffer = new TextFieldParser.ChangeBufferFunction(this.ReadToBuffer);
			string text = this.ReadNextLine(ref this.m_Position, changeBuffer);
			if (text == null)
			{
				this.FinishReading();
				return null;
			}
			checked
			{
				this.m_LineNumber += 1L;
				return text.TrimEnd(new char[]
				{
					'\r',
					'\n'
				});
			}
		}

		/// <summary>
		///               Reads all fields on the current line, returns them as an array of strings, and advances the cursor to the next line containing data.
		///           </summary>
		/// <returns>String ().
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000243 RID: 579 RVA: 0x0000B9F8 File Offset: 0x0000A9F8
		public string[] ReadFields()
		{
			if (this.m_Reader == null | this.m_Buffer == null)
			{
				return null;
			}
			this.ValidateReadyToRead();
			switch (this.m_TextFieldType)
			{
			case FieldType.Delimited:
				return this.ParseDelimitedLine();
			case FieldType.FixedWidth:
				return this.ParseFixedWidthLine();
			default:
				return null;
			}
		}

		/// <summary>
		///               Reads the specified number of characters without advancing the cursor.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <param name="numberOfChars">Int32. Number of characters to read. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000244 RID: 580 RVA: 0x0000BA48 File Offset: 0x0000AA48
		public string PeekChars(int numberOfChars)
		{
			if (numberOfChars <= 0)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("numberOfChars", "TextFieldParser_NumberOfCharsMustBePositive", new string[]
				{
					"numberOfChars"
				});
			}
			if (this.m_Reader == null | this.m_Buffer == null)
			{
				return null;
			}
			if (this.m_EndOfData)
			{
				return null;
			}
			string text = this.PeekNextDataLine();
			if (text == null)
			{
				this.m_EndOfData = true;
				return null;
			}
			text = text.TrimEnd(new char[]
			{
				'\r',
				'\n'
			});
			if (text.Length < numberOfChars)
			{
				return text;
			}
			StringInfo stringInfo = new StringInfo(text);
			return stringInfo.SubstringByTextElements(0, numberOfChars);
		}

		/// <summary>
		///               Reads the remainder of the text file and returns it as a string.
		///           </summary>
		/// <returns>String.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000245 RID: 581 RVA: 0x0000BAE4 File Offset: 0x0000AAE4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public string ReadToEnd()
		{
			if (this.m_Reader == null | this.m_Buffer == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(this.m_Buffer.Length);
			stringBuilder.Append(this.m_Buffer, this.m_Position, checked(this.m_CharsRead - this.m_Position));
			stringBuilder.Append(this.m_Reader.ReadToEnd());
			this.FinishReading();
			return stringBuilder.ToString();
		}

		/// <summary>
		///               Denotes whether fields are enclosed in quotation marks when parsing a delimited file.
		///           </summary>
		/// <returns>Boolean.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000BB54 File Offset: 0x0000AB54
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000BB68 File Offset: 0x0000AB68
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public bool HasFieldsEnclosedInQuotes
		{
			get
			{
				return this.m_HasFieldsEnclosedInQuotes;
			}
			set
			{
				this.m_HasFieldsEnclosedInQuotes = value;
			}
		}

		/// <summary>
		///               Closes the current TextFieldParser object.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000248 RID: 584 RVA: 0x0000BB74 File Offset: 0x0000AB74
		public void Close()
		{
			this.CloseReader();
		}

		/// <summary>
		///               Releases resources used by the <see cref="T:Microsoft.VisualBasic.FileIO.TextFieldParser" /> object.
		///           </summary>
		// Token: 0x06000249 RID: 585 RVA: 0x0000BB7C File Offset: 0x0000AB7C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		///               Releases resources used by the <see cref="T:Microsoft.VisualBasic.FileIO.TextFieldParser" /> object.
		///           </summary>
		/// <param name="disposing">
		///               Boolean. True releases both managed and unmanaged resources; False releases only unmanaged resouces.
		///           </param>
		// Token: 0x0600024A RID: 586 RVA: 0x0000BB8C File Offset: 0x0000AB8C
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (!this.m_Disposed)
				{
					this.Close();
				}
				this.m_Disposed = true;
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000BBA8 File Offset: 0x0000ABA8
		private void ValidateFieldTypeEnumValue(FieldType value, string paramName)
		{
			if (value < FieldType.Delimited || value > FieldType.FixedWidth)
			{
				throw new InvalidEnumArgumentException(paramName, (int)value, typeof(FieldType));
			}
		}

		/// <summary>
		///               Allows the <see cref="T:Microsoft.VisualBasic.FileIO.TextFieldParser" /> object to attempt to free resources and perform other cleanup operations before it is reclaimed by garbage collection.
		///           </summary>
		// Token: 0x0600024C RID: 588 RVA: 0x0000BBC4 File Offset: 0x0000ABC4
		protected override void Finalize()
		{
			this.Dispose(false);
			base.Finalize();
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000BBD4 File Offset: 0x0000ABD4
		private void CloseReader()
		{
			this.FinishReading();
			if (this.m_Reader != null)
			{
				if (!this.m_LeaveOpen)
				{
					this.m_Reader.Close();
				}
				this.m_Reader = null;
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000BC00 File Offset: 0x0000AC00
		private void FinishReading()
		{
			this.m_LineNumber = -1L;
			this.m_EndOfData = true;
			this.m_Buffer = null;
			this.m_DelimiterRegex = null;
			this.m_BeginQuotesRegex = null;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000BC28 File Offset: 0x0000AC28
		private void InitializeFromPath(string path, Encoding defaultEncoding, bool detectEncoding)
		{
			if (Operators.CompareString(path, "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException("path");
			}
			if (defaultEncoding == null)
			{
				throw ExceptionUtils.GetArgumentNullException("defaultEncoding");
			}
			string path2 = this.ValidatePath(path);
			FileStream stream = new FileStream(path2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			this.m_Reader = new StreamReader(stream, defaultEncoding, detectEncoding);
			this.ReadToBuffer();
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000BC84 File Offset: 0x0000AC84
		private void InitializeFromStream(Stream stream, Encoding defaultEncoding, bool detectEncoding)
		{
			if (stream == null)
			{
				throw ExceptionUtils.GetArgumentNullException("stream");
			}
			if (!stream.CanRead)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("stream", "TextFieldParser_StreamNotReadable", new string[]
				{
					"stream"
				});
			}
			if (defaultEncoding == null)
			{
				throw ExceptionUtils.GetArgumentNullException("defaultEncoding");
			}
			this.m_Reader = new StreamReader(stream, defaultEncoding, detectEncoding);
			this.ReadToBuffer();
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000BCEC File Offset: 0x0000ACEC
		private string ValidatePath(string path)
		{
			string text = FileSystem.NormalizeFilePath(path, "path");
			if (!File.Exists(text))
			{
				throw new FileNotFoundException(Utils.GetResourceString("IO_FileNotFound_Path", new string[]
				{
					text
				}));
			}
			return text;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000BD2C File Offset: 0x0000AD2C
		private bool IgnoreLine(string line)
		{
			if (line == null)
			{
				return false;
			}
			string text = line.Trim();
			if (text.Length == 0)
			{
				return true;
			}
			if (this.m_CommentTokens != null)
			{
				foreach (string text2 in this.m_CommentTokens)
				{
					if (Operators.CompareString(text2, "", false) != 0)
					{
						if (text.StartsWith(text2, StringComparison.Ordinal))
						{
							return true;
						}
						if (line.StartsWith(text2, StringComparison.Ordinal))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000BDA0 File Offset: 0x0000ADA0
		private int ReadToBuffer()
		{
			this.m_Position = 0;
			int num = this.m_Buffer.Length;
			if (num > 4096)
			{
				num = 4096;
				this.m_Buffer = new char[checked(num - 1 + 1)];
			}
			this.m_CharsRead = this.m_Reader.Read(this.m_Buffer, 0, num);
			return this.m_CharsRead;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000BDFC File Offset: 0x0000ADFC
		private int SlideCursorToStartOfBuffer()
		{
			checked
			{
				if (this.m_Position > 0)
				{
					int num = this.m_Buffer.Length;
					int num2 = this.m_CharsRead - this.m_Position;
					char[] array = new char[num - 1 + 1];
					Array.Copy(this.m_Buffer, this.m_Position, array, 0, num2);
					int num3 = this.m_Reader.Read(array, num2, num - num2);
					this.m_CharsRead = num2 + num3;
					this.m_Position = 0;
					this.m_Buffer = array;
					return num3;
				}
				return 0;
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000BE78 File Offset: 0x0000AE78
		private int IncreaseBufferSize()
		{
			this.m_PeekPosition = this.m_CharsRead;
			checked
			{
				int num = this.m_Buffer.Length + 4096;
				if (num > this.m_MaxBufferSize)
				{
					throw ExceptionUtils.GetInvalidOperationException("TextFieldParser_BufferExceededMaxSize", new string[0]);
				}
				char[] array = new char[num - 1 + 1];
				Array.Copy(this.m_Buffer, array, this.m_Buffer.Length);
				int num2 = this.m_Reader.Read(array, this.m_Buffer.Length, 4096);
				this.m_Buffer = array;
				this.m_CharsRead += num2;
				return num2;
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000BF0C File Offset: 0x0000AF0C
		private string ReadNextDataLine()
		{
			TextFieldParser.ChangeBufferFunction changeBuffer = new TextFieldParser.ChangeBufferFunction(this.ReadToBuffer);
			checked
			{
				string text;
				do
				{
					text = this.ReadNextLine(ref this.m_Position, changeBuffer);
					this.m_LineNumber += 1L;
				}
				while (this.IgnoreLine(text));
				if (text == null)
				{
					this.CloseReader();
				}
				return text;
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000BF58 File Offset: 0x0000AF58
		private string PeekNextDataLine()
		{
			TextFieldParser.ChangeBufferFunction changeBuffer = new TextFieldParser.ChangeBufferFunction(this.IncreaseBufferSize);
			this.SlideCursorToStartOfBuffer();
			this.m_PeekPosition = 0;
			string text;
			do
			{
				text = this.ReadNextLine(ref this.m_PeekPosition, changeBuffer);
			}
			while (this.IgnoreLine(text));
			return text;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000BF9C File Offset: 0x0000AF9C
		private string ReadNextLine(ref int Cursor, TextFieldParser.ChangeBufferFunction ChangeBuffer)
		{
			if (Cursor == this.m_CharsRead && ChangeBuffer() == 0)
			{
				return null;
			}
			StringBuilder stringBuilder = null;
			checked
			{
				int i;
				char value;
				for (;;)
				{
					int num = Cursor;
					int num2 = this.m_CharsRead - 1;
					for (i = num; i <= num2; i++)
					{
						value = this.m_Buffer[i];
						if (Operators.CompareString(Conversions.ToString(value), "\r", false) == 0 | Operators.CompareString(Conversions.ToString(value), "\n", false) == 0)
						{
							goto Block_3;
						}
					}
					int num3 = this.m_CharsRead - Cursor;
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(num3 + 10);
					}
					stringBuilder.Append(this.m_Buffer, Cursor, num3);
					if (ChangeBuffer() <= 0)
					{
						goto Block_12;
					}
				}
				Block_3:
				if (stringBuilder != null)
				{
					stringBuilder.Append(this.m_Buffer, Cursor, i - Cursor + 1);
				}
				else
				{
					stringBuilder = new StringBuilder(i + 1);
					stringBuilder.Append(this.m_Buffer, Cursor, i - Cursor + 1);
				}
				Cursor = i + 1;
				if (Operators.CompareString(Conversions.ToString(value), "\r", false) == 0)
				{
					if (Cursor < this.m_CharsRead)
					{
						if (Operators.CompareString(Conversions.ToString(this.m_Buffer[Cursor]), "\n", false) == 0)
						{
							Cursor++;
							stringBuilder.Append("\n");
						}
					}
					else if (ChangeBuffer() > 0 && Operators.CompareString(Conversions.ToString(this.m_Buffer[Cursor]), "\n", false) == 0)
					{
						Cursor++;
						stringBuilder.Append("\n");
					}
				}
				return stringBuilder.ToString();
				Block_12:
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C120 File Offset: 0x0000B120
		private string[] ParseDelimitedLine()
		{
			string text = this.ReadNextDataLine();
			if (text == null)
			{
				return null;
			}
			checked
			{
				long num = this.m_LineNumber - 1L;
				int i = 0;
				List<string> list = new List<string>();
				int endOfLineIndex = this.GetEndOfLineIndex(text);
				while (i <= endOfLineIndex)
				{
					Match match = null;
					bool flag = false;
					if (this.m_HasFieldsEnclosedInQuotes)
					{
						match = this.BeginQuotesRegex.Match(text, i);
						flag = match.Success;
					}
					if (flag)
					{
						i = match.Index + match.Length;
						QuoteDelimitedFieldBuilder quoteDelimitedFieldBuilder = new QuoteDelimitedFieldBuilder(this.m_DelimiterWithEndCharsRegex, this.m_SpaceChars);
						quoteDelimitedFieldBuilder.BuildField(text, i);
						if (quoteDelimitedFieldBuilder.MalformedLine)
						{
							this.m_ErrorLine = text.TrimEnd(new char[]
							{
								'\r',
								'\n'
							});
							this.m_ErrorLineNumber = num;
							throw new MalformedLineException(Utils.GetResourceString("TextFieldParser_MalFormedDelimitedLine", new string[]
							{
								num.ToString(CultureInfo.InvariantCulture)
							}), num);
						}
						string text3;
						if (!quoteDelimitedFieldBuilder.FieldFinished)
						{
							do
							{
								int length = text.Length;
								string text2 = this.ReadNextDataLine();
								if (text2 == null)
								{
									goto Block_6;
								}
								if (text.Length + text2.Length > this.m_MaxLineSize)
								{
									goto Block_7;
								}
								text += text2;
								endOfLineIndex = this.GetEndOfLineIndex(text);
								quoteDelimitedFieldBuilder.BuildField(text, length);
								if (quoteDelimitedFieldBuilder.MalformedLine)
								{
									goto Block_8;
								}
							}
							while (!quoteDelimitedFieldBuilder.FieldFinished);
							text3 = quoteDelimitedFieldBuilder.Field;
							i = quoteDelimitedFieldBuilder.Index + quoteDelimitedFieldBuilder.DelimiterLength;
							goto IL_286;
							Block_6:
							this.m_ErrorLine = text.TrimEnd(new char[]
							{
								'\r',
								'\n'
							});
							this.m_ErrorLineNumber = num;
							throw new MalformedLineException(Utils.GetResourceString("TextFieldParser_MalFormedDelimitedLine", new string[]
							{
								num.ToString(CultureInfo.InvariantCulture)
							}), num);
							Block_7:
							this.m_ErrorLine = text.TrimEnd(new char[]
							{
								'\r',
								'\n'
							});
							this.m_ErrorLineNumber = num;
							throw new MalformedLineException(Utils.GetResourceString("TextFieldParser_MaxLineSizeExceeded", new string[]
							{
								num.ToString(CultureInfo.InvariantCulture)
							}), num);
							Block_8:
							this.m_ErrorLine = text.TrimEnd(new char[]
							{
								'\r',
								'\n'
							});
							this.m_ErrorLineNumber = num;
							throw new MalformedLineException(Utils.GetResourceString("TextFieldParser_MalFormedDelimitedLine", new string[]
							{
								num.ToString(CultureInfo.InvariantCulture)
							}), num);
						}
						text3 = quoteDelimitedFieldBuilder.Field;
						i = quoteDelimitedFieldBuilder.Index + quoteDelimitedFieldBuilder.DelimiterLength;
						IL_286:
						if (this.m_TrimWhiteSpace)
						{
							text3 = text3.Trim();
						}
						list.Add(text3);
					}
					else
					{
						Match match2 = this.m_DelimiterRegex.Match(text, i);
						string text3;
						if (!match2.Success)
						{
							text3 = text.Substring(i).TrimEnd(new char[]
							{
								'\r',
								'\n'
							});
							if (this.m_TrimWhiteSpace)
							{
								text3 = text3.Trim();
							}
							list.Add(text3);
							break;
						}
						text3 = text.Substring(i, match2.Index - i);
						if (this.m_TrimWhiteSpace)
						{
							text3 = text3.Trim();
						}
						list.Add(text3);
						i = match2.Index + match2.Length;
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C46C File Offset: 0x0000B46C
		private string[] ParseFixedWidthLine()
		{
			string text = this.ReadNextDataLine();
			if (text == null)
			{
				return null;
			}
			text = text.TrimEnd(new char[]
			{
				'\r',
				'\n'
			});
			StringInfo line = new StringInfo(text);
			checked
			{
				this.ValidateFixedWidthLine(line, this.m_LineNumber - 1L);
				int num = 0;
				int num2 = this.m_FieldWidths.Length - 1;
				string[] array = new string[num2 + 1];
				int num3 = 0;
				int num4 = num2;
				for (int i = num3; i <= num4; i++)
				{
					array[i] = this.GetFixedWidthField(line, num, this.m_FieldWidths[i]);
					num += this.m_FieldWidths[i];
				}
				return array;
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C508 File Offset: 0x0000B508
		private string GetFixedWidthField(StringInfo Line, int Index, int FieldLength)
		{
			string text;
			if (FieldLength > 0)
			{
				text = Line.SubstringByTextElements(Index, FieldLength);
			}
			else if (Index >= Line.LengthInTextElements)
			{
				text = string.Empty;
			}
			else
			{
				text = Line.SubstringByTextElements(Index).TrimEnd(new char[]
				{
					'\r',
					'\n'
				});
			}
			if (this.m_TrimWhiteSpace)
			{
				return text.Trim();
			}
			return text;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C564 File Offset: 0x0000B564
		private int GetEndOfLineIndex(string Line)
		{
			int length = Line.Length;
			if (length == 1)
			{
				return length;
			}
			checked
			{
				if (Operators.CompareString(Conversions.ToString(Line[length - 2]), "\r", false) == 0 | Operators.CompareString(Conversions.ToString(Line[length - 2]), "\n", false) == 0)
				{
					return length - 2;
				}
				if (Operators.CompareString(Conversions.ToString(Line[length - 1]), "\r", false) == 0 | Operators.CompareString(Conversions.ToString(Line[length - 1]), "\n", false) == 0)
				{
					return length - 1;
				}
				return length;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C600 File Offset: 0x0000B600
		private void ValidateFixedWidthLine(StringInfo Line, long LineNumber)
		{
			if (Line.LengthInTextElements < this.m_LineLength)
			{
				this.m_ErrorLine = Line.String;
				this.m_ErrorLineNumber = checked(this.m_LineNumber - 1L);
				throw new MalformedLineException(Utils.GetResourceString("TextFieldParser_MalFormedFixedWidthLine", new string[]
				{
					LineNumber.ToString(CultureInfo.InvariantCulture)
				}), LineNumber);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C660 File Offset: 0x0000B660
		private void ValidateFieldWidths()
		{
			if (this.m_FieldWidths == null)
			{
				throw ExceptionUtils.GetInvalidOperationException("TextFieldParser_FieldWidthsNothing", new string[0]);
			}
			if (this.m_FieldWidths.Length == 0)
			{
				throw ExceptionUtils.GetInvalidOperationException("TextFieldParser_FieldWidthsNothing", new string[0]);
			}
			checked
			{
				int num = this.m_FieldWidths.Length - 1;
				this.m_LineLength = 0;
				int num2 = 0;
				int num3 = num - 1;
				for (int i = num2; i <= num3; i++)
				{
					this.m_LineLength += this.m_FieldWidths[i];
				}
				if (this.m_FieldWidths[num] > 0)
				{
					this.m_LineLength += this.m_FieldWidths[num];
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C6FC File Offset: 0x0000B6FC
		private void ValidateFieldWidthsOnInput(int[] Widths)
		{
			checked
			{
				int num = Widths.Length - 1;
				int num2 = 0;
				int num3 = num - 1;
				for (int i = num2; i <= num3; i++)
				{
					if (Widths[i] < 1)
					{
						throw ExceptionUtils.GetArgumentExceptionWithArgName("FieldWidths", "TextFieldParser_FieldWidthsMustPositive", new string[]
						{
							"FieldWidths"
						});
					}
				}
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C748 File Offset: 0x0000B748
		private void ValidateAndEscapeDelimiters()
		{
			if (this.m_Delimiters == null)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("Delimiters", "TextFieldParser_DelimitersNothing", new string[]
				{
					"Delimiters"
				});
			}
			if (this.m_Delimiters.Length == 0)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("Delimiters", "TextFieldParser_DelimitersNothing", new string[]
				{
					"Delimiters"
				});
			}
			int num = this.m_Delimiters.Length;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(this.EndQuotePattern + "(");
			int num2 = 0;
			checked
			{
				int num3 = num - 1;
				for (int i = num2; i <= num3; i++)
				{
					if (this.m_Delimiters[i] != null)
					{
						if (this.m_HasFieldsEnclosedInQuotes && this.m_Delimiters[i].IndexOf('"') > -1)
						{
							throw ExceptionUtils.GetInvalidOperationException("TextFieldParser_IllegalDelimiter", new string[0]);
						}
						string str = Regex.Escape(this.m_Delimiters[i]);
						stringBuilder.Append(str + "|");
						stringBuilder2.Append(str + "|");
					}
				}
				this.m_SpaceChars = this.WhitespaceCharacters;
				this.m_DelimiterRegex = new Regex(stringBuilder.ToString(0, stringBuilder.Length - 1), RegexOptions.CultureInvariant);
				stringBuilder.Append("\r|\n");
				this.m_DelimiterWithEndCharsRegex = new Regex(stringBuilder.ToString(), RegexOptions.CultureInvariant);
				stringBuilder2.Append("\r|\n)|\"$");
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C8B0 File Offset: 0x0000B8B0
		private void ValidateReadyToRead()
		{
			if (this.m_NeedPropertyCheck | this.ArrayHasChanged())
			{
				switch (this.m_TextFieldType)
				{
				case FieldType.Delimited:
					this.ValidateAndEscapeDelimiters();
					break;
				case FieldType.FixedWidth:
					this.ValidateFieldWidths();
					break;
				}
				if (this.m_CommentTokens != null)
				{
					foreach (string text in this.m_CommentTokens)
					{
						if (Operators.CompareString(text, "", false) != 0 && (this.m_HasFieldsEnclosedInQuotes & this.m_TextFieldType == FieldType.Delimited) && string.Compare(text.Trim(), "\"", StringComparison.Ordinal) == 0)
						{
							throw ExceptionUtils.GetInvalidOperationException("TextFieldParser_InvalidComment", new string[0]);
						}
					}
				}
				this.m_NeedPropertyCheck = false;
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000C960 File Offset: 0x0000B960
		private void ValidateDelimiters(string[] delimiterArray)
		{
			if (delimiterArray == null)
			{
				return;
			}
			foreach (string text in delimiterArray)
			{
				if (Operators.CompareString(text, "", false) == 0)
				{
					throw ExceptionUtils.GetArgumentExceptionWithArgName("Delimiters", "TextFieldParser_DelimiterNothing", new string[]
					{
						"Delimiters"
					});
				}
				if (text.IndexOfAny(new char[]
				{
					'\r',
					'\n'
				}) > -1)
				{
					throw ExceptionUtils.GetArgumentExceptionWithArgName("Delimiters", "TextFieldParser_EndCharsInDelimiter", new string[0]);
				}
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C9EC File Offset: 0x0000B9EC
		private bool ArrayHasChanged()
		{
			checked
			{
				switch (this.m_TextFieldType)
				{
				case FieldType.Delimited:
				{
					if (this.m_Delimiters == null)
					{
						return false;
					}
					int lowerBound = this.m_DelimitersCopy.GetLowerBound(0);
					int upperBound = this.m_DelimitersCopy.GetUpperBound(0);
					int num = lowerBound;
					int num2 = upperBound;
					for (int i = num; i <= num2; i++)
					{
						if (Operators.CompareString(this.m_Delimiters[i], this.m_DelimitersCopy[i], false) != 0)
						{
							return true;
						}
					}
					break;
				}
				case FieldType.FixedWidth:
				{
					if (this.m_FieldWidths == null)
					{
						return false;
					}
					int lowerBound = this.m_FieldWidthsCopy.GetLowerBound(0);
					int upperBound = this.m_FieldWidthsCopy.GetUpperBound(0);
					int num3 = lowerBound;
					int num4 = upperBound;
					for (int j = num3; j <= num4; j++)
					{
						if (this.m_FieldWidths[j] != this.m_FieldWidthsCopy[j])
						{
							return true;
						}
					}
					break;
				}
				}
				return false;
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000CAB8 File Offset: 0x0000BAB8
		private void CheckCommentTokensForWhitespace(string[] tokens)
		{
			if (tokens == null)
			{
				return;
			}
			foreach (string input in tokens)
			{
				if (this.m_WhiteSpaceRegEx.IsMatch(input))
				{
					throw ExceptionUtils.GetArgumentExceptionWithArgName("CommentTokens", "TextFieldParser_WhitespaceInToken", new string[0]);
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000CB04 File Offset: 0x0000BB04
		private Regex BeginQuotesRegex
		{
			get
			{
				if (this.m_BeginQuotesRegex == null)
				{
					string pattern = string.Format(CultureInfo.InvariantCulture, "\\G[{0}]*\"", new object[]
					{
						this.WhitespacePattern
					});
					this.m_BeginQuotesRegex = new Regex(pattern, RegexOptions.CultureInvariant);
				}
				return this.m_BeginQuotesRegex;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000CB54 File Offset: 0x0000BB54
		private string EndQuotePattern
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "\"[{0}]*", new object[]
				{
					this.WhitespacePattern
				});
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000CB84 File Offset: 0x0000BB84
		private string WhitespaceCharacters
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (int charCode in this.m_WhitespaceCodes)
				{
					char c = Strings.ChrW(charCode);
					if (!this.CharacterIsInDelimiter(c))
					{
						stringBuilder.Append(c);
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000CBD8 File Offset: 0x0000BBD8
		private string WhitespacePattern
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (int charCode in this.m_WhitespaceCodes)
				{
					char testCharacter = Strings.ChrW(charCode);
					if (!this.CharacterIsInDelimiter(testCharacter))
					{
						stringBuilder.Append("\\u" + charCode.ToString("X4", CultureInfo.InvariantCulture));
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CC44 File Offset: 0x0000BC44
		private bool CharacterIsInDelimiter(char testCharacter)
		{
			foreach (string text in this.m_Delimiters)
			{
				if (text.IndexOf(testCharacter) > -1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400014A RID: 330
		private bool m_Disposed;

		// Token: 0x0400014B RID: 331
		private TextReader m_Reader;

		// Token: 0x0400014C RID: 332
		private string[] m_CommentTokens;

		// Token: 0x0400014D RID: 333
		private long m_LineNumber;

		// Token: 0x0400014E RID: 334
		private bool m_EndOfData;

		// Token: 0x0400014F RID: 335
		private string m_ErrorLine;

		// Token: 0x04000150 RID: 336
		private long m_ErrorLineNumber;

		// Token: 0x04000151 RID: 337
		private FieldType m_TextFieldType;

		// Token: 0x04000152 RID: 338
		private int[] m_FieldWidths;

		// Token: 0x04000153 RID: 339
		private string[] m_Delimiters;

		// Token: 0x04000154 RID: 340
		private int[] m_FieldWidthsCopy;

		// Token: 0x04000155 RID: 341
		private string[] m_DelimitersCopy;

		// Token: 0x04000156 RID: 342
		private Regex m_DelimiterRegex;

		// Token: 0x04000157 RID: 343
		private Regex m_DelimiterWithEndCharsRegex;

		// Token: 0x04000158 RID: 344
		private const RegexOptions REGEX_OPTIONS = RegexOptions.CultureInvariant;

		// Token: 0x04000159 RID: 345
		private int[] m_WhitespaceCodes;

		// Token: 0x0400015A RID: 346
		private Regex m_BeginQuotesRegex;

		// Token: 0x0400015B RID: 347
		private Regex m_WhiteSpaceRegEx;

		// Token: 0x0400015C RID: 348
		private bool m_TrimWhiteSpace;

		// Token: 0x0400015D RID: 349
		private int m_Position;

		// Token: 0x0400015E RID: 350
		private int m_PeekPosition;

		// Token: 0x0400015F RID: 351
		private int m_CharsRead;

		// Token: 0x04000160 RID: 352
		private bool m_NeedPropertyCheck;

		// Token: 0x04000161 RID: 353
		private const int DEFAULT_BUFFER_LENGTH = 4096;

		// Token: 0x04000162 RID: 354
		private const int DEFAULT_BUILDER_INCREASE = 10;

		// Token: 0x04000163 RID: 355
		private char[] m_Buffer;

		// Token: 0x04000164 RID: 356
		private int m_LineLength;

		// Token: 0x04000165 RID: 357
		private bool m_HasFieldsEnclosedInQuotes;

		// Token: 0x04000166 RID: 358
		private string m_SpaceChars;

		// Token: 0x04000167 RID: 359
		private int m_MaxLineSize;

		// Token: 0x04000168 RID: 360
		private int m_MaxBufferSize;

		// Token: 0x04000169 RID: 361
		private const string BEGINS_WITH_QUOTE = "\\G[{0}]*\"";

		// Token: 0x0400016A RID: 362
		private const string ENDING_QUOTE = "\"[{0}]*";

		// Token: 0x0400016B RID: 363
		private bool m_LeaveOpen;

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x06000274 RID: 628
		private delegate int ChangeBufferFunction();
	}
}
