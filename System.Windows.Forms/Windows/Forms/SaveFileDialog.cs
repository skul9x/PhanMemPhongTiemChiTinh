using System;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	/// <summary>Prompts the user to select a location for saving a file. This class cannot be inherited.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000351 RID: 849
	[Designer("System.Windows.Forms.Design.SaveFileDialogDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionSaveFileDialog")]
	public sealed class SaveFileDialog : FileDialog
	{
		/// <summary>Gets or sets a value indicating whether the dialog box prompts the user for permission to create a file if the user specifies a file that does not exist.</summary>
		/// <returns>true if the dialog box prompts the user before creating a file if the user specifies a file name that does not exist; false if the dialog box automatically creates the new file without prompting the user for permission. The default value is false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06003783 RID: 14211 RVA: 0x000F7804 File Offset: 0x000F5A04
		// (set) Token: 0x06003784 RID: 14212 RVA: 0x000F7811 File Offset: 0x000F5A11
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("SaveFileDialogCreatePrompt")]
		public bool CreatePrompt
		{
			get
			{
				return base.GetOption(8192);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				base.SetOption(8192, value);
			}
		}

		/// <summary>Gets or sets a value indicating whether the Save As dialog box displays a warning if the user specifies a file name that already exists.</summary>
		/// <returns>true if the dialog box prompts the user before overwriting an existing file if the user specifies a file name that already exists; false if the dialog box automatically overwrites the existing file without prompting the user for permission. The default value is true.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06003785 RID: 14213 RVA: 0x000F7829 File Offset: 0x000F5A29
		// (set) Token: 0x06003786 RID: 14214 RVA: 0x000F7832 File Offset: 0x000F5A32
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("SaveFileDialogOverWritePrompt")]
		public bool OverwritePrompt
		{
			get
			{
				return base.GetOption(2);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				base.SetOption(2, value);
			}
		}

		/// <summary>Opens the file with read/write permission selected by the user.</summary>
		/// <returns>The read/write file selected by the user.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06003787 RID: 14215 RVA: 0x000F7848 File Offset: 0x000F5A48
		public Stream OpenFile()
		{
			IntSecurity.FileDialogSaveFile.Demand();
			string text = base.FileNamesInternal[0];
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentNullException("FileName");
			}
			Stream result = null;
			new FileIOPermission(FileIOPermissionAccess.AllAccess, IntSecurity.UnsafeGetFullPath(text)).Assert();
			try
			{
				result = new FileStream(text, FileMode.Create, FileAccess.ReadWrite);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x000F78B4 File Offset: 0x000F5AB4
		private bool PromptFileCreate(string fileName)
		{
			return base.MessageBoxWithFocusRestore(SR.GetString("FileDialogCreatePrompt", new object[]
			{
				fileName
			}), base.DialogCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x000F78D9 File Offset: 0x000F5AD9
		private bool PromptFileOverwrite(string fileName)
		{
			return base.MessageBoxWithFocusRestore(SR.GetString("FileDialogOverwritePrompt", new object[]
			{
				fileName
			}), base.DialogCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x000F7900 File Offset: 0x000F5B00
		internal override bool PromptUserIfAppropriate(string fileName)
		{
			return base.PromptUserIfAppropriate(fileName) && ((this.options & 2) == 0 || !FileDialog.FileExists(fileName) || base.UseVistaDialogInternal || this.PromptFileOverwrite(fileName)) && ((this.options & 8192) == 0 || FileDialog.FileExists(fileName) || this.PromptFileCreate(fileName));
		}

		/// <summary>Resets all dialog box options to their default values.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600378B RID: 14219 RVA: 0x000F795F File Offset: 0x000F5B5F
		public override void Reset()
		{
			base.Reset();
			base.SetOption(2, true);
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x000F796F File Offset: 0x000F5B6F
		internal override void EnsureFileDialogPermission()
		{
			IntSecurity.FileDialogSaveFile.Demand();
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x000F797C File Offset: 0x000F5B7C
		internal override bool RunFileDialog(NativeMethods.OPENFILENAME_I ofn)
		{
			IntSecurity.FileDialogSaveFile.Demand();
			bool saveFileName = UnsafeNativeMethods.GetSaveFileName(ofn);
			if (!saveFileName)
			{
				int num = SafeNativeMethods.CommDlgExtendedError();
				if (num == 12290)
				{
					throw new InvalidOperationException(SR.GetString("FileDialogInvalidFileName", new object[]
					{
						base.FileName
					}));
				}
			}
			return saveFileName;
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x000F79CC File Offset: 0x000F5BCC
		internal override string[] ProcessVistaFiles(FileDialogNative.IFileDialog dialog)
		{
			FileDialogNative.IFileSaveDialog fileSaveDialog = (FileDialogNative.IFileSaveDialog)dialog;
			FileDialogNative.IShellItem item;
			dialog.GetResult(out item);
			return new string[]
			{
				FileDialog.GetFilePathFromShellItem(item)
			};
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x000F79F7 File Offset: 0x000F5BF7
		internal override FileDialogNative.IFileDialog CreateVistaDialog()
		{
			return (FileDialogNative.NativeFileSaveDialog)new FileDialogNative.FileSaveDialogRCW();
		}
	}
}
