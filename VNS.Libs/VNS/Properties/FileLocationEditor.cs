using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace VNS.Properties
{
	// Token: 0x02000077 RID: 119
	public class FileLocationEditor : UITypeEditor
	{
		// Token: 0x060003C2 RID: 962 RVA: 0x0001D538 File Offset: 0x0001B738
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001D54C File Offset: 0x0001B74C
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

		// Token: 0x060003C4 RID: 964 RVA: 0x0001D5D0 File Offset: 0x0001B7D0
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
