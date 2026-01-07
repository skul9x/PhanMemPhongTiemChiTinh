using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000040 RID: 64
	public class ImageEditor : UITypeEditor
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x0001C458 File Offset: 0x0001A658
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = a.a("ᒪᓕᓕᒉᓒᓖᓊᓐᓎᒉᒯᓒᓕᓎᓜᒑᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᒤᒓᓎᓖᓏᒤᒓᓠᓖᓏᒒᓥᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᒤᒓᓎᓖᓏᒤᒓᓠᓖᓏᓥᒫᓒᓝᓖᓊᓙᒉᓏᓒᓕᓎᓜᒉᒑᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᒒᓥᒓᒗᓋᓖᓙᒤᒓᓐᓒᓏᒤᒓᒗᓓᓙᓐᒤᒓᓓᓙᓎᓐᒤᒓᒗᓙᓗᓐᒤᒓᒗᓒᓌᓘᓥᒶᓎᓝᓊᓏᓒᓕᓎᓜᒑᒓᓎᓖᓏᒤᒓᓠᓖᓏᒒᓥᒓᓎᓖᓏᒤᒓᓠᓖᓏ");
				DialogResult dialogResult = openFileDialog.ShowDialog();
				if (dialogResult == DialogResult.OK)
				{
					FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
					if (fileInfo.Exists)
					{
						value = Image.FromFile(openFileDialog.FileName);
					}
				}
			}
			return value;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001C4CC File Offset: 0x0001A6CC
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance != null;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001C4DC File Offset: 0x0001A6DC
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				Image image = e.Value as Image;
				if (image != null)
				{
					try
					{
						e.Graphics.DrawImage(image, e.Bounds, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
						return;
					}
					catch
					{
					}
				}
				e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
			}
		}
	}
}
