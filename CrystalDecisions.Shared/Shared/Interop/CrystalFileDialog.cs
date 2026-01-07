using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;

namespace CrystalDecisions.Shared.Interop
{
	// Token: 0x02000016 RID: 22
	[DefaultEvent("FileOk")]
	[DefaultProperty("FileName")]
	public abstract class CrystalFileDialog : CommonDialog
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x0000557A File Offset: 0x0000457A
		internal CrystalFileDialog()
		{
			this.Reset();
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000558C File Offset: 0x0000458C
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000055A9 File Offset: 0x000045A9
		[DefaultValue(true)]
		public bool AddExtension
		{
			get
			{
				return this.GetOption(int.MinValue);
			}
			set
			{
				this.SetOption(int.MinValue, value);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000055BC File Offset: 0x000045BC
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000055D9 File Offset: 0x000045D9
		[DefaultValue(false)]
		public virtual bool CheckFileExists
		{
			get
			{
				return this.GetOption(4096);
			}
			set
			{
				this.SetOption(4096, value);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000055EC File Offset: 0x000045EC
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005609 File Offset: 0x00004609
		[DefaultValue(true)]
		public bool CheckPathExists
		{
			get
			{
				return this.GetOption(2048);
			}
			set
			{
				this.SetOption(2048, value);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000561C File Offset: 0x0000461C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005644 File Offset: 0x00004644
		[DefaultValue("")]
		public string DefaultExt
		{
			get
			{
				return (this.defaultExt == null) ? "" : this.defaultExt;
			}
			set
			{
				if (value != null)
				{
					if (value.StartsWith("."))
					{
						value = value.Substring(1);
					}
					else if (value.Length == 0)
					{
						value = null;
					}
				}
				this.defaultExt = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005694 File Offset: 0x00004694
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000056B4 File Offset: 0x000046B4
		[DefaultValue(true)]
		public bool DereferenceLinks
		{
			get
			{
				return !this.GetOption(1048576);
			}
			set
			{
				this.SetOption(1048576, !value);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000056C8 File Offset: 0x000046C8
		internal string DialogCaption
		{
			get
			{
				int windowTextLength = SafeNativeMethods.GetWindowTextLength(this.dialogHWnd);
				StringBuilder stringBuilder = new StringBuilder(windowTextLength);
				UnsafeNativeMethods.GetWindowText(this.dialogHWnd, stringBuilder, stringBuilder.Capacity + 1);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005708 File Offset: 0x00004708
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00005760 File Offset: 0x00004760
		[DefaultValue("")]
		public string FileName
		{
			get
			{
				string result;
				if (this.fileNames == null)
				{
					result = "";
				}
				else if (this.fileNames[0].Length > 0)
				{
					result = this.fileNames[0];
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.fileNames = null;
				}
				else
				{
					this.fileNames = new string[]
					{
						value
					};
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00005798 File Offset: 0x00004798
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string[] FileNames
		{
			get
			{
				return this.FileNamesInternal;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000057B4 File Offset: 0x000047B4
		internal string[] FileNamesInternal
		{
			get
			{
				string[] result;
				if (this.fileNames == null)
				{
					result = new string[0];
				}
				else
				{
					result = (string[])this.fileNames.Clone();
				}
				return result;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000057F4 File Offset: 0x000047F4
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x0000581C File Offset: 0x0000481C
		[DefaultValue("")]
		[Localizable(true)]
		public string Filter
		{
			get
			{
				return (this.filter == null) ? "" : this.filter;
			}
			set
			{
				if (value != this.filter)
				{
					if (value != null && value.Length > 0)
					{
						string[] array = value.Split(new char[]
						{
							'|'
						});
						if (array == null || array.Length % 2 != 0)
						{
							throw new ArgumentException(SharedSys.GetString("FileDialogInvalidFilter"));
						}
					}
					else
					{
						value = null;
					}
					this.filter = value;
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000589C File Offset: 0x0000489C
		private string[] FilterExtensions
		{
			get
			{
				string text = this.filter;
				ArrayList arrayList = new ArrayList();
				if (this.defaultExt != null)
				{
					arrayList.Add(this.defaultExt);
				}
				if (text != null)
				{
					string[] array = text.Split(new char[]
					{
						'|'
					});
					if (this.filterIndex * 2 - 1 >= array.Length)
					{
						throw new InvalidOperationException(SharedSys.GetString("FileDialogInvalidFilterIndex"));
					}
					string[] array2 = array[this.filterIndex * 2 - 1].Split(new char[]
					{
						';'
					});
					foreach (string text2 in array2)
					{
						int num = text2.LastIndexOf('.');
						if (num >= 0)
						{
							arrayList.Add(text2.Substring(num + 1, text2.Length - (num + 1)));
						}
					}
				}
				string[] array4 = new string[arrayList.Count];
				arrayList.CopyTo(array4, 0);
				return array4;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000059BC File Offset: 0x000049BC
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000059D4 File Offset: 0x000049D4
		[DefaultValue(1)]
		public int FilterIndex
		{
			get
			{
				return this.filterIndex;
			}
			set
			{
				this.filterIndex = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000059E0 File Offset: 0x000049E0
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005A07 File Offset: 0x00004A07
		[DefaultValue("")]
		public string InitialDirectory
		{
			get
			{
				return (this.initialDir == null) ? "" : this.initialDir;
			}
			set
			{
				this.initialDir = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005A14 File Offset: 0x00004A14
		protected virtual IntPtr Instance
		{
			[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
			[UIPermission(SecurityAction.Demand, Window = UIPermissionWindow.AllWindows)]
			get
			{
				return UnsafeNativeMethods.GetModuleHandle(null);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00005A2C File Offset: 0x00004A2C
		protected int Options
		{
			get
			{
				return this.options & 1051421;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005A4C File Offset: 0x00004A4C
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00005A65 File Offset: 0x00004A65
		[DefaultValue(false)]
		public bool RestoreDirectory
		{
			get
			{
				return this.GetOption(8);
			}
			set
			{
				this.SetOption(8, value);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005A74 File Offset: 0x00004A74
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005A8E File Offset: 0x00004A8E
		[DefaultValue(false)]
		public bool ShowHelp
		{
			get
			{
				return this.GetOption(16);
			}
			set
			{
				this.SetOption(16, value);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005A9C File Offset: 0x00004A9C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005AC3 File Offset: 0x00004AC3
		[Localizable(true)]
		[DefaultValue("")]
		public string Title
		{
			get
			{
				return (this.title == null) ? "" : this.title;
			}
			set
			{
				this.title = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005AD0 File Offset: 0x00004AD0
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005AF0 File Offset: 0x00004AF0
		[DefaultValue(true)]
		public bool ValidateNames
		{
			get
			{
				return !this.GetOption(256);
			}
			set
			{
				this.SetOption(256, !value);
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000D7 RID: 215 RVA: 0x00005B03 File Offset: 0x00004B03
		// (remove) Token: 0x060000D8 RID: 216 RVA: 0x00005B18 File Offset: 0x00004B18
		public event CancelEventHandler FileOk
		{
			add
			{
				base.Events.AddHandler(CrystalFileDialog.EventFileOk, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalFileDialog.EventFileOk, value);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005B30 File Offset: 0x00004B30
		private bool DoFileOk(IntPtr lpOFN)
		{
			NativeMethodsWindows.OPENFILENAME_I openfilename_I = (NativeMethodsWindows.OPENFILENAME_I)UnsafeNativeMethods.PtrToStructure(lpOFN, typeof(NativeMethodsWindows.OPENFILENAME_I));
			int num = this.options;
			int num2 = this.filterIndex;
			string[] array = this.fileNames;
			bool flag = false;
			try
			{
				this.options = ((this.options & -2) | (openfilename_I.Flags & 1));
				this.filterIndex = openfilename_I.nFilterIndex;
				this.charBuffer.PutCoTaskMem(openfilename_I.lpstrFile);
				if ((this.options & 512) == 0)
				{
					this.fileNames = new string[]
					{
						this.charBuffer.GetString()
					};
				}
				else
				{
					this.fileNames = this.GetMultiselectFiles(this.charBuffer);
				}
				if (this.ProcessFileNames())
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs();
					try
					{
						this.OnFileOk(cancelEventArgs);
						flag = !cancelEventArgs.Cancel;
					}
					catch (Exception t)
					{
						Application.OnThreadException(t);
					}
					catch
					{
						Application.OnThreadException(new CrystalReportsException("Non-CLS Exception"));
					}
				}
			}
			finally
			{
				if (!flag)
				{
					this.options = num;
					this.filterIndex = num2;
					this.fileNames = array;
				}
			}
			return flag;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005C9C File Offset: 0x00004C9C
		private string[] GetMultiselectFiles(NativeMethodsWindows.CharBuffer charBuffer)
		{
			string text = charBuffer.GetString();
			string text2 = charBuffer.GetString();
			string[] result;
			if (text2.Length == 0)
			{
				result = new string[]
				{
					text
				};
			}
			else
			{
				if (text[text.Length - 1] != '\\')
				{
					text += "\\";
				}
				ArrayList arrayList = new ArrayList();
				do
				{
					if (text2[0] != '\\' && (text2.Length <= 3 || text2[1] != ':' || text2[2] != '\\'))
					{
						text2 = text + text2;
					}
					arrayList.Add(text2);
					text2 = charBuffer.GetString();
				}
				while (text2.Length > 0);
				string[] array = new string[arrayList.Count];
				arrayList.CopyTo(array, 0);
				result = array;
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005D88 File Offset: 0x00004D88
		internal bool GetOption(int option)
		{
			return (this.options & option) != 0;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005DA8 File Offset: 0x00004DA8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override IntPtr HookProc(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam)
		{
			if (msg == 78)
			{
				this.dialogHWnd = UnsafeNativeMethods.GetParent(hWnd);
				UnsafeNativeMethods.OFNOTIFY ofnotify = (UnsafeNativeMethods.OFNOTIFY)UnsafeNativeMethods.PtrToStructure(lparam, typeof(UnsafeNativeMethods.OFNOTIFY));
				int hdr_code = ofnotify.hdr_code;
				if (hdr_code != -606)
				{
					if (hdr_code == -601)
					{
						CrystalFileDialog.MoveToScreenCenter(this.dialogHWnd);
					}
				}
				else if (!this.DoFileOk(ofnotify.lpOFN))
				{
					UnsafeNativeMethods.SetWindowLong(hWnd, 0, NativeMethodsWindows.InvalidIntPtr);
					return NativeMethodsWindows.InvalidIntPtr;
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005E40 File Offset: 0x00004E40
		internal static void MoveToScreenCenter(IntPtr hWnd)
		{
			NativeMethodsWindows.RECT rect = default(NativeMethodsWindows.RECT);
			UnsafeNativeMethods.GetWindowRect(hWnd, ref rect);
			Rectangle workingArea = Screen.GetWorkingArea(Control.MousePosition);
			int x = workingArea.X + (workingArea.Width - rect.right + rect.left) / 2;
			int y = workingArea.Y + (workingArea.Height - rect.bottom + rect.top) / 3;
			SafeNativeMethods.SetWindowPos(hWnd, IntPtr.Zero, x, y, 0, 0, 21);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005EC0 File Offset: 0x00004EC0
		private static string MakeFilterString(string s)
		{
			string result;
			if (s == null)
			{
				result = null;
			}
			else
			{
				int length = s.Length;
				char[] array = new char[length + 2];
				s.CopyTo(0, array, 0, length);
				for (int i = 0; i < length; i++)
				{
					if (array[i] == '|')
					{
						array[i] = '\0';
					}
				}
				array[length + 1] = '\0';
				result = new string(array);
			}
			return result;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005F34 File Offset: 0x00004F34
		protected void OnFileOk(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = (CancelEventHandler)base.Events[CrystalFileDialog.EventFileOk];
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005F6C File Offset: 0x00004F6C
		private bool ProcessFileNames()
		{
			if ((this.options & 256) == 0)
			{
				string[] filterExtensions = this.FilterExtensions;
				for (int i = 0; i < this.fileNames.Length; i++)
				{
					string text = this.fileNames[i];
					if ((this.options & -2147483648) != 0 && !Path.HasExtension(text))
					{
						bool flag = (this.options & 4096) != 0;
						for (int j = 0; j < filterExtensions.Length; j++)
						{
							string extension = Path.GetExtension(text);
							string text2 = text.Substring(0, text.Length - extension.Length);
							if (filterExtensions[j].IndexOfAny(new char[]
							{
								'*',
								'?'
							}) == -1)
							{
								text2 = text2 + "." + filterExtensions[j];
							}
							if (!flag || File.Exists(text2))
							{
								text = text2;
								break;
							}
						}
						this.fileNames[i] = text;
					}
					if (!this.PromptUserIfAppropriate(text))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000060BC File Offset: 0x000050BC
		internal bool MessageBoxWithFocusRestore(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			IntPtr focus = UnsafeNativeMethods.GetFocus();
			bool result;
			try
			{
				result = (MessageBox.Show(message, caption, buttons, icon) == DialogResult.Yes);
			}
			finally
			{
				UnsafeNativeMethods.SetFocus(focus);
			}
			return result;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006104 File Offset: 0x00005104
		private void PromptFileNotFound(string fileName)
		{
			this.MessageBoxWithFocusRestore(SharedSys.GetString("FileDialogFileNotFound", new object[]
			{
				fileName
			}), this.DialogCaption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00006138 File Offset: 0x00005138
		protected virtual bool PromptUserIfAppropriate(string fileName)
		{
			if ((this.options & 4096) != 0)
			{
				bool flag = false;
				try
				{
					flag = File.Exists(fileName);
				}
				finally
				{
				}
				if (!flag)
				{
					this.PromptFileNotFound(fileName);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006194 File Offset: 0x00005194
		public override void Reset()
		{
			this.options = -2147481596;
			this.title = null;
			this.initialDir = null;
			this.defaultExt = null;
			this.fileNames = null;
			this.filter = null;
			this.filterIndex = 1;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000061CC File Offset: 0x000051CC
		[DummyPermission(SecurityAction.Demand)]
		protected override bool RunDialog(IntPtr hWndOwner)
		{
			NativeMethodsWindows.WndProc lpfnHook = new NativeMethodsWindows.WndProc(this.HookProc);
			NativeMethodsWindows.OPENFILENAME_I openfilename_I = new NativeMethodsWindows.OPENFILENAME_I();
			bool result;
			try
			{
				this.charBuffer = NativeMethodsWindows.CharBuffer.CreateBuffer(8192);
				if (this.fileNames != null)
				{
					this.charBuffer.PutString(this.fileNames[0]);
				}
				openfilename_I.lStructSize = Marshal.SizeOf(typeof(NativeMethodsWindows.OPENFILENAME_I));
				try
				{
					if (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5)
					{
						openfilename_I.lStructSize = 76;
					}
				}
				finally
				{
				}
				openfilename_I.hwndOwner = hWndOwner;
				openfilename_I.hInstance = this.Instance;
				openfilename_I.lpstrFilter = CrystalFileDialog.MakeFilterString(this.filter);
				openfilename_I.nFilterIndex = this.filterIndex;
				openfilename_I.lpstrFile = this.charBuffer.AllocCoTaskMem();
				openfilename_I.nMaxFile = 8192;
				openfilename_I.lpstrInitialDir = this.initialDir;
				openfilename_I.lpstrTitle = this.title;
				openfilename_I.Flags = (this.Options | 8912928);
				openfilename_I.lpfnHook = lpfnHook;
				openfilename_I.FlagsEx = 16777216;
				if (this.defaultExt != null && this.AddExtension)
				{
					openfilename_I.lpstrDefExt = this.defaultExt;
				}
				result = this.RunFileDialog(openfilename_I);
			}
			finally
			{
				this.charBuffer = null;
				if (openfilename_I.lpstrFile != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(openfilename_I.lpstrFile);
				}
			}
			return result;
		}

		// Token: 0x060000E6 RID: 230
		internal abstract bool RunFileDialog(NativeMethodsWindows.OPENFILENAME_I ofn);

		// Token: 0x060000E7 RID: 231 RVA: 0x0000638C File Offset: 0x0000538C
		internal void SetOption(int option, bool value)
		{
			if (value)
			{
				this.options |= option;
			}
			else
			{
				this.options &= ~option;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000063C8 File Offset: 0x000053C8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(base.ToString() + ": Title: " + this.Title + ", FileName: ");
			try
			{
				stringBuilder.Append(this.FileName);
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<");
				stringBuilder.Append(ex.GetType().FullName);
				stringBuilder.Append(">");
			}
			catch
			{
				stringBuilder.Append("<Non-CLS Exception>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000067 RID: 103
		private const int FILEBUFSIZE = 8192;

		// Token: 0x04000068 RID: 104
		internal const int OPTION_ADDEXTENSION = -2147483648;

		// Token: 0x04000069 RID: 105
		protected static readonly object EventFileOk = new object();

		// Token: 0x0400006A RID: 106
		internal int options;

		// Token: 0x0400006B RID: 107
		private string title;

		// Token: 0x0400006C RID: 108
		private string initialDir;

		// Token: 0x0400006D RID: 109
		private string defaultExt;

		// Token: 0x0400006E RID: 110
		private string[] fileNames;

		// Token: 0x0400006F RID: 111
		private string filter;

		// Token: 0x04000070 RID: 112
		private int filterIndex;

		// Token: 0x04000071 RID: 113
		private NativeMethodsWindows.CharBuffer charBuffer;

		// Token: 0x04000072 RID: 114
		private IntPtr dialogHWnd;
	}
}
