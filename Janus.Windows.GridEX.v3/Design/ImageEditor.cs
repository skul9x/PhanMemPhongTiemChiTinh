using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001B1 RID: 433
	public class ImageEditor : UITypeEditor
	{
		// Token: 0x06001C38 RID: 7224 RVA: 0x000A9170 File Offset: 0x000A7370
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
						try
						{
							value = Image.FromFile(openFileDialog.FileName);
						}
						catch
						{
							throw new ArgumentException();
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000A91E8 File Offset: 0x000A73E8
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000A91FE File Offset: 0x000A73FE
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance != null;
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000A9210 File Offset: 0x000A7410
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				Image image = (Image)e.Value;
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
