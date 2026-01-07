using System;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200007C RID: 124
	public class ZoneHelper
	{
		// Token: 0x060006C2 RID: 1730 RVA: 0x00021638 File Offset: 0x00020638
		public static ContentCollection Contents(Zone z)
		{
			ContentCollection contentCollection = new ContentCollection();
			foreach (object obj in z.Windows)
			{
				Window window = (Window)obj;
				WindowContent windowContent = window as WindowContent;
				if (windowContent != null)
				{
					foreach (object obj2 in windowContent.Contents)
					{
						Content value = (Content)obj2;
						contentCollection.Add(value);
					}
				}
			}
			return contentCollection;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00021710 File Offset: 0x00020710
		public static StringCollection ContentNames(Zone z)
		{
			StringCollection stringCollection = new StringCollection();
			foreach (object obj in z.Windows)
			{
				Window window = (Window)obj;
				WindowContent windowContent = window as WindowContent;
				if (windowContent != null)
				{
					foreach (object obj2 in windowContent.Contents)
					{
						Content content = (Content)obj2;
						stringCollection.Add(content.Title);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000217F0 File Offset: 0x000207F0
		public static StringCollection ContentNamesInPriority(Zone z, Content c)
		{
			StringCollection stringCollection = new StringCollection();
			foreach (object obj in z.Windows)
			{
				Window window = (Window)obj;
				WindowContent windowContent = window as WindowContent;
				if (windowContent != null)
				{
					if (windowContent.Contents.Contains(c))
					{
						foreach (object obj2 in windowContent.Contents)
						{
							Content content = (Content)obj2;
							stringCollection.Insert(0, content.Title);
						}
					}
					else
					{
						foreach (object obj3 in windowContent.Contents)
						{
							Content content2 = (Content)obj3;
							stringCollection.Add(content2.Title);
						}
					}
				}
			}
			return stringCollection;
		}
	}
}
