using System;
using System.Collections;
using System.ComponentModel;

namespace Leadtools.Forms.Internal
{
	// Token: 0x02000019 RID: 25
	internal class LEADPropertySorter : ExpandableObjectConverter
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x00007A54 File Offset: 0x00005C54
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00007A64 File Offset: 0x00005C64
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(value, attributes);
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = properties.GetEnumerator();
			try
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 6;
						continue;
					case 2:
					{
						Attribute attribute;
						LEADPropertyOrderAttribute leadpropertyOrderAttribute = (LEADPropertyOrderAttribute)attribute;
						PropertyDescriptor propertyDescriptor;
						arrayList.Add(new LEADPropertyOrderPair(propertyDescriptor.Name, leadpropertyOrderAttribute.Order));
						num = 1;
						continue;
					}
					case 3:
					{
						Attribute attribute;
						if (attribute != null)
						{
							num = 2;
							continue;
						}
						PropertyDescriptor propertyDescriptor;
						arrayList.Add(new LEADPropertyOrderPair(propertyDescriptor.Name, 0));
						num = 4;
						continue;
					}
					case 6:
						goto IL_214;
					case 7:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						PropertyDescriptor propertyDescriptor = (PropertyDescriptor)enumerator.Current;
						Attribute attribute = propertyDescriptor.Attributes[typeof(LEADPropertyOrderAttribute)];
						num = 3;
						continue;
					}
					}
					IL_1AE:
					num = 7;
					continue;
					goto IL_1AE;
				}
				IL_214:
				goto IL_FB;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							disposable.Dispose();
							num2 = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_269;
						case 2:
							goto IL_267;
						}
						break;
					}
				}
				IL_267:
				IL_269:;
			}
			goto IL_26A;
			ArrayList arrayList2;
			for (;;)
			{
				IL_FB:
				arrayList.Sort();
				arrayList2 = new ArrayList();
				IEnumerator enumerator2 = arrayList.GetEnumerator();
				try
				{
					int num3 = 4;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_9D;
						case 1:
							num3 = 0;
							continue;
						case 3:
						{
							if (!enumerator2.MoveNext())
							{
								num3 = 1;
								continue;
							}
							LEADPropertyOrderPair leadpropertyOrderPair = (LEADPropertyOrderPair)enumerator2.Current;
							arrayList2.Add(leadpropertyOrderPair.Name);
							num3 = 2;
							continue;
						}
						}
						IL_47:
						num3 = 3;
						continue;
						goto IL_47;
					}
					IL_9D:
					break;
				}
				finally
				{
					for (;;)
					{
						if (true)
						{
						}
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num4 = 0;
						for (;;)
						{
							switch (num4)
							{
							case 0:
								if (disposable2 != null)
								{
									num4 = 2;
									continue;
								}
								goto IL_FA;
							case 1:
								goto IL_F8;
							case 2:
								disposable2.Dispose();
								num4 = 1;
								continue;
							}
							break;
						}
					}
					IL_F8:
					IL_FA:;
				}
			}
			IL_26A:
			return properties.Sort((string[])arrayList2.ToArray(typeof(string)));
		}
	}
}
