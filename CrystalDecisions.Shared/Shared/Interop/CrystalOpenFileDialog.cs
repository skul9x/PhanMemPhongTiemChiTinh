using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace CrystalDecisions.Shared.Interop
{
	// Token: 0x02000017 RID: 23
	public sealed class CrystalOpenFileDialog : CrystalFileDialog
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000647C File Offset: 0x0000547C
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00006494 File Offset: 0x00005494
		[DefaultValue(true)]
		public override bool CheckFileExists
		{
			get
			{
				return base.CheckFileExists;
			}
			set
			{
				base.CheckFileExists = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000064A0 File Offset: 0x000054A0
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000064BD File Offset: 0x000054BD
		[DefaultValue(false)]
		public bool Multiselect
		{
			get
			{
				return base.GetOption(512);
			}
			set
			{
				base.SetOption(512, value);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000064D0 File Offset: 0x000054D0
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000064E9 File Offset: 0x000054E9
		[DefaultValue(false)]
		public bool ReadOnlyChecked
		{
			get
			{
				return base.GetOption(1);
			}
			set
			{
				base.SetOption(1, value);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000064F8 File Offset: 0x000054F8
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00006514 File Offset: 0x00005514
		[DefaultValue(false)]
		public bool ShowReadOnly
		{
			get
			{
				return !base.GetOption(4);
			}
			set
			{
				base.SetOption(4, !value);
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006524 File Offset: 0x00005524
		public Stream OpenFile()
		{
			string text = base.FileNamesInternal[0];
			if (text == null || text == "")
			{
				throw new ArgumentNullException("FileName");
			}
			Stream result = null;
			try
			{
				result = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read);
			}
			finally
			{
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006588 File Offset: 0x00005588
		public override void Reset()
		{
			base.Reset();
			base.SetOption(4096, true);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000065A0 File Offset: 0x000055A0
		internal override bool RunFileDialog(NativeMethodsWindows.OPENFILENAME_I ofn)
		{
			bool openFileName = UnsafeNativeMethods.GetOpenFileName(ofn);
			if (!openFileName)
			{
				string fileName = base.FileName;
				if (fileName == null)
				{
					return openFileName;
				}
				switch (SafeNativeMethods.CommDlgExtendedError())
				{
				case 12289:
					throw new InvalidOperationException(SharedSys.GetString("FileDialogSubLassFailure"));
				case 12290:
					throw new InvalidOperationException(SharedSys.GetString("FileDialogInvalidFileName", new object[]
					{
						base.FileName
					}));
				case 12291:
					throw new InvalidOperationException(SharedSys.GetString("FileDialogBufferTooSmall"));
				}
			}
			else
			{
				string text = base.FileName.ToLower(CultureInfo.InvariantCulture);
				int num = text.IndexOf(SharedUtils.RAS_SCHEME);
				if (num > 0)
				{
					base.FileName = base.FileName.Substring(num);
					return openFileName;
				}
				int num2 = text.IndexOf(SharedUtils.ENTERPRISE_SCHEME);
				if (num2 > 0)
				{
					base.FileName = base.FileName.Substring(num2);
					return openFileName;
				}
				int num3 = text.IndexOf(SharedUtils.ENTERPRISE_CUID);
				if (num3 > 0)
				{
					base.FileName = base.FileName.Substring(num3);
					return openFileName;
				}
				int startIndex = text.IndexOf(SharedUtils.ENTERPRISE_RUID);
				if (num3 > 0)
				{
					base.FileName = base.FileName.Substring(startIndex);
					return openFileName;
				}
			}
			return openFileName;
		}
	}
}
