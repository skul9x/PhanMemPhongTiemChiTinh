using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000ED RID: 237
	public class ImageEditor : UITypeEditor
	{
		// Token: 0x06000FBE RID: 4030 RVA: 0x0006B4A4 File Offset: 0x000696A4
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

		// Token: 0x06000FBF RID: 4031 RVA: 0x0006B502 File Offset: 0x00069702
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0006B518 File Offset: 0x00069718
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance != null;
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0006B528 File Offset: 0x00069728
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
