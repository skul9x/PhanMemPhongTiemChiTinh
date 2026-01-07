using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace VNS.Properties
{
	// Token: 0x02000011 RID: 17
	public class FileLocationEditor : UITypeEditor
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00004700 File Offset: 0x00002900
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00004714 File Offset: 0x00002914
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

		// Token: 0x0600013D RID: 317 RVA: 0x00004798 File Offset: 0x00002998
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
