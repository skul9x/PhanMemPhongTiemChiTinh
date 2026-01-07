using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200006F RID: 111
	public class FileLocationEditor : UITypeEditor
	{
		// Token: 0x060004C7 RID: 1223 RVA: 0x000218A4 File Offset: 0x0001FAA4
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000218B8 File Offset: 0x0001FAB8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
				openFileDialog.InitialDirectory = baseDirectory;
				openFileDialog.RestoreDirectory = true;
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					string fileName = openFileDialog.FileName;
					return this.GetRelativePath(fileName, baseDirectory);
				}
			}
			return value;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0002193C File Offset: 0x0001FB3C
		private string GetRelativePath(string filespec, string folder)
		{
			Uri uri = new Uri(filespec);
			if (!folder.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				folder += Path.DirectorySeparatorChar;
			}
			Uri uri2 = new Uri(folder);
			return Uri.UnescapeDataString(uri2.MakeRelativeUri(uri).ToString().Replace('/', Path.DirectorySeparatorChar));
		}
	}
}
