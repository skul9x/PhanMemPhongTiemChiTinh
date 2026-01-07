using System;

namespace Castle.Core.Internal
{
	// Token: 0x0200001C RID: 28
	public abstract class TopologicalSortAlgo
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00002998 File Offset: 0x00001998
		public static IVertex[] Sort(IVertex[] graphNodes)
		{
			ColorsSet colorsSet = new ColorsSet(graphNodes);
			TimestampSet discovery = new TimestampSet();
			TimestampSet finish = new TimestampSet();
			LinkedList linkedList = new LinkedList();
			int num = 0;
			foreach (IVertex vertex in graphNodes)
			{
				if (colorsSet.ColorOf(vertex) == VertexColor.White)
				{
					TopologicalSortAlgo.Visit(vertex, colorsSet, discovery, finish, linkedList, ref num);
				}
			}
			return (IVertex[])linkedList.ToArray(typeof(IVertex));
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002A0C File Offset: 0x00001A0C
		private static void Visit(IVertex node, ColorsSet colors, TimestampSet discovery, TimestampSet finish, LinkedList list, ref int time)
		{
			colors.Set(node, VertexColor.Gray);
			discovery.Register(node, time++);
			foreach (IVertex vertex in node.Adjacencies)
			{
				if (colors.ColorOf(vertex) == VertexColor.White)
				{
					TopologicalSortAlgo.Visit(vertex, colors, discovery, finish, list, ref time);
				}
			}
			finish.Register(node, time++);
			list.AddFirst(node);
			colors.Set(node, VertexColor.Black);
		}
	}
}
