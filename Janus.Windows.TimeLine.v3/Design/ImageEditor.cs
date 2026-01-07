using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x0200006B RID: 107
	public class ImageEditor : UITypeEditor
	{
		// Token: 0x06000929 RID: 2345 RVA: 0x00034B28 File Offset: 0x00032D28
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

		// Token: 0x0600092A RID: 2346 RVA: 0x00034B86 File Offset: 0x00032D86
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.Modal;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00034B9C File Offset: 0x00032D9C
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance != null;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00034BAC File Offset: 0x00032DAC
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(e.Context.Instance)[a.a("ᒲᓖᓊᓐᓎ")];
				if (propertyDescriptor != null)
				{
					Image image = (Image)propertyDescriptor.GetValue(e.Context.Instance);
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
}
