using System;

namespace zlib
{
	// Token: 0x02000022 RID: 34
	internal sealed class Deflate
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x0000BA84 File Offset: 0x0000AA84
		internal Deflate()
		{
			this.dyn_ltree = new short[Deflate.HEAP_SIZE * 2];
			this.dyn_dtree = new short[122];
			this.bl_tree = new short[78];
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000BB1C File Offset: 0x0000AB1C
		internal void lm_init()
		{
			this.window_size = 2 * this.w_size;
			this.head[this.hash_size - 1] = 0;
			for (int i = 0; i < this.hash_size - 1; i++)
			{
				this.head[i] = 0;
			}
			this.max_lazy_match = Deflate.config_table[this.level].max_lazy;
			this.good_match = Deflate.config_table[this.level].good_length;
			this.nice_match = Deflate.config_table[this.level].nice_length;
			this.max_chain_length = Deflate.config_table[this.level].max_chain;
			this.strstart = 0;
			this.block_start = 0;
			this.lookahead = 0;
			this.match_length = (this.prev_length = 2);
			this.match_available = 0;
			this.ins_h = 0;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000BBF4 File Offset: 0x0000ABF4
		internal void tr_init()
		{
			this.l_desc.dyn_tree = this.dyn_ltree;
			this.l_desc.stat_desc = StaticTree.static_l_desc;
			this.d_desc.dyn_tree = this.dyn_dtree;
			this.d_desc.stat_desc = StaticTree.static_d_desc;
			this.bl_desc.dyn_tree = this.bl_tree;
			this.bl_desc.stat_desc = StaticTree.static_bl_desc;
			this.bi_buf = 0;
			this.bi_valid = 0;
			this.last_eob_len = 8;
			this.init_block();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000BC80 File Offset: 0x0000AC80
		internal void init_block()
		{
			for (int i = 0; i < Deflate.L_CODES; i++)
			{
				this.dyn_ltree[i * 2] = 0;
			}
			for (int j = 0; j < 30; j++)
			{
				this.dyn_dtree[j * 2] = 0;
			}
			for (int k = 0; k < 19; k++)
			{
				this.bl_tree[k * 2] = 0;
			}
			this.dyn_ltree[512] = 1;
			this.opt_len = (this.static_len = 0);
			this.last_lit = (this.matches = 0);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000BD08 File Offset: 0x0000AD08
		internal void pqdownheap(short[] tree, int k)
		{
			int num = this.heap[k];
			for (int i = k << 1; i <= this.heap_len; i <<= 1)
			{
				if (i < this.heap_len && Deflate.smaller(tree, this.heap[i + 1], this.heap[i], this.depth))
				{
					i++;
				}
				if (Deflate.smaller(tree, num, this.heap[i], this.depth))
				{
					break;
				}
				this.heap[k] = this.heap[i];
				k = i;
			}
			this.heap[k] = num;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000BD91 File Offset: 0x0000AD91
		internal static bool smaller(short[] tree, int n, int m, byte[] depth)
		{
			return tree[n * 2] < tree[m * 2] || (tree[n * 2] == tree[m * 2] && depth[n] <= depth[m]);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000BDBC File Offset: 0x0000ADBC
		internal void scan_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			tree[(max_code + 1) * 2 + 1] = (short)SupportClass.Identity(65535L);
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						this.bl_tree[num6 * 2] = (short)((int)this.bl_tree[num6 * 2] + num3);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							short[] array = this.bl_tree;
							int num7 = num6 * 2;
							array[num7] += 1;
						}
						short[] array2 = this.bl_tree;
						int num8 = 32;
						array2[num8] += 1;
					}
					else if (num3 <= 10)
					{
						short[] array3 = this.bl_tree;
						int num9 = 34;
						array3[num9] += 1;
					}
					else
					{
						short[] array4 = this.bl_tree;
						int num10 = 36;
						array4[num10] += 1;
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000BEF0 File Offset: 0x0000AEF0
		internal int build_bl_tree()
		{
			this.scan_tree(this.dyn_ltree, this.l_desc.max_code);
			this.scan_tree(this.dyn_dtree, this.d_desc.max_code);
			this.bl_desc.build_tree(this);
			int num = 18;
			while (num >= 3 && this.bl_tree[(int)(Tree.bl_order[num] * 2 + 1)] == 0)
			{
				num--;
			}
			this.opt_len += 3 * (num + 1) + 5 + 5 + 4;
			return num;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000BF74 File Offset: 0x0000AF74
		internal void send_all_trees(int lcodes, int dcodes, int blcodes)
		{
			this.send_bits(lcodes - 257, 5);
			this.send_bits(dcodes - 1, 5);
			this.send_bits(blcodes - 4, 4);
			for (int i = 0; i < blcodes; i++)
			{
				this.send_bits((int)this.bl_tree[(int)(Tree.bl_order[i] * 2 + 1)], 3);
			}
			this.send_tree(this.dyn_ltree, lcodes - 1);
			this.send_tree(this.dyn_dtree, dcodes - 1);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000BFE8 File Offset: 0x0000AFE8
		internal void send_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						do
						{
							this.send_code(num6, this.bl_tree);
						}
						while (--num3 != 0);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							this.send_code(num6, this.bl_tree);
							num3--;
						}
						this.send_code(16, this.bl_tree);
						this.send_bits(num3 - 3, 2);
					}
					else if (num3 <= 10)
					{
						this.send_code(17, this.bl_tree);
						this.send_bits(num3 - 3, 3);
					}
					else
					{
						this.send_code(18, this.bl_tree);
						this.send_bits(num3 - 11, 7);
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000C0F5 File Offset: 0x0000B0F5
		internal void put_byte(byte[] p, int start, int len)
		{
			Array.Copy(p, start, this.pending_buf, this.pending, len);
			this.pending += len;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000C11C File Offset: 0x0000B11C
		internal void put_byte(byte c)
		{
			this.pending_buf[this.pending++] = c;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000C142 File Offset: 0x0000B142
		internal void put_short(int w)
		{
			this.put_byte((byte)w);
			this.put_byte((byte)SupportClass.URShift(w, 8));
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000C15A File Offset: 0x0000B15A
		internal void putShortMSB(int b)
		{
			this.put_byte((byte)(b >> 8));
			this.put_byte((byte)b);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000C16E File Offset: 0x0000B16E
		internal void send_code(int c, short[] tree)
		{
			this.send_bits((int)tree[c * 2] & 65535, (int)tree[c * 2 + 1] & 65535);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000C190 File Offset: 0x0000B190
		internal void send_bits(int value_Renamed, int length)
		{
			if (this.bi_valid > 16 - length)
			{
				this.bi_buf = (short)((ushort)this.bi_buf | (ushort)(value_Renamed << this.bi_valid & 65535));
				this.put_short((int)this.bi_buf);
				this.bi_buf = (short)SupportClass.URShift(value_Renamed, 16 - this.bi_valid);
				this.bi_valid += length - 16;
				return;
			}
			this.bi_buf = (short)((ushort)this.bi_buf | (ushort)(value_Renamed << this.bi_valid & 65535));
			this.bi_valid += length;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000C234 File Offset: 0x0000B234
		internal void _tr_align()
		{
			this.send_bits(2, 3);
			this.send_code(256, StaticTree.static_ltree);
			this.bi_flush();
			if (1 + this.last_eob_len + 10 - this.bi_valid < 9)
			{
				this.send_bits(2, 3);
				this.send_code(256, StaticTree.static_ltree);
				this.bi_flush();
			}
			this.last_eob_len = 7;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000C29C File Offset: 0x0000B29C
		internal bool _tr_tally(int dist, int lc)
		{
			this.pending_buf[this.d_buf + this.last_lit * 2] = (byte)SupportClass.URShift(dist, 8);
			this.pending_buf[this.d_buf + this.last_lit * 2 + 1] = (byte)dist;
			this.pending_buf[this.l_buf + this.last_lit] = (byte)lc;
			this.last_lit++;
			if (dist == 0)
			{
				short[] array = this.dyn_ltree;
				int num = lc * 2;
				array[num] += 1;
			}
			else
			{
				this.matches++;
				dist--;
				short[] array2 = this.dyn_ltree;
				int num2 = ((int)Tree._length_code[lc] + 256 + 1) * 2;
				array2[num2] += 1;
				short[] array3 = this.dyn_dtree;
				int num3 = Tree.d_code(dist) * 2;
				array3[num3] += 1;
			}
			if ((this.last_lit & 8191) == 0 && this.level > 2)
			{
				int num4 = this.last_lit * 8;
				int num5 = this.strstart - this.block_start;
				for (int i = 0; i < 30; i++)
				{
					num4 = (int)((long)num4 + (long)this.dyn_dtree[i * 2] * (5L + (long)Tree.extra_dbits[i]));
				}
				num4 = SupportClass.URShift(num4, 3);
				if (this.matches < this.last_lit / 2 && num4 < num5 / 2)
				{
					return true;
				}
			}
			return this.last_lit == this.lit_bufsize - 1;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000C40C File Offset: 0x0000B40C
		internal void compress_block(short[] ltree, short[] dtree)
		{
			int num = 0;
			if (this.last_lit != 0)
			{
				do
				{
					int num2 = ((int)this.pending_buf[this.d_buf + num * 2] << 8 & 65280) | (int)(this.pending_buf[this.d_buf + num * 2 + 1] & byte.MaxValue);
					int num3 = (int)(this.pending_buf[this.l_buf + num] & byte.MaxValue);
					num++;
					if (num2 == 0)
					{
						this.send_code(num3, ltree);
					}
					else
					{
						int num4 = (int)Tree._length_code[num3];
						this.send_code(num4 + 256 + 1, ltree);
						int num5 = Tree.extra_lbits[num4];
						if (num5 != 0)
						{
							num3 -= Tree.base_length[num4];
							this.send_bits(num3, num5);
						}
						num2--;
						num4 = Tree.d_code(num2);
						this.send_code(num4, dtree);
						num5 = Tree.extra_dbits[num4];
						if (num5 != 0)
						{
							num2 -= Tree.base_dist[num4];
							this.send_bits(num2, num5);
						}
					}
				}
				while (num < this.last_lit);
			}
			this.send_code(256, ltree);
			this.last_eob_len = (int)ltree[513];
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000C514 File Offset: 0x0000B514
		internal void set_data_type()
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			while (i < 7)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 128)
			{
				num += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 256)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			this.data_type = ((num2 > SupportClass.URShift(num, 2)) ? 0 : 1);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000C58C File Offset: 0x0000B58C
		internal void bi_flush()
		{
			if (this.bi_valid == 16)
			{
				this.put_short((int)this.bi_buf);
				this.bi_buf = 0;
				this.bi_valid = 0;
				return;
			}
			if (this.bi_valid >= 8)
			{
				this.put_byte((byte)this.bi_buf);
				this.bi_buf = (short)SupportClass.URShift((int)this.bi_buf, 8);
				this.bi_valid -= 8;
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000C5F5 File Offset: 0x0000B5F5
		internal void bi_windup()
		{
			if (this.bi_valid > 8)
			{
				this.put_short((int)this.bi_buf);
			}
			else if (this.bi_valid > 0)
			{
				this.put_byte((byte)this.bi_buf);
			}
			this.bi_buf = 0;
			this.bi_valid = 0;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000C632 File Offset: 0x0000B632
		internal void copy_block(int buf, int len, bool header)
		{
			this.bi_windup();
			this.last_eob_len = 8;
			if (header)
			{
				this.put_short((int)((short)len));
				this.put_short((int)((short)(~(short)len)));
			}
			this.put_byte(this.window, buf, len);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000C663 File Offset: 0x0000B663
		internal void flush_block_only(bool eof)
		{
			this._tr_flush_block((this.block_start >= 0) ? this.block_start : -1, this.strstart - this.block_start, eof);
			this.block_start = this.strstart;
			this.strm.flush_pending();
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000C6A4 File Offset: 0x0000B6A4
		internal int deflate_stored(int flush)
		{
			int num = 65535;
			if (num > this.pending_buf_size - 5)
			{
				num = this.pending_buf_size - 5;
			}
			for (;;)
			{
				if (this.lookahead <= 1)
				{
					this.fill_window();
					if (this.lookahead == 0 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_D7;
					}
				}
				this.strstart += this.lookahead;
				this.lookahead = 0;
				int num2 = this.block_start + num;
				if (this.strstart == 0 || this.strstart >= num2)
				{
					this.lookahead = this.strstart - num2;
					this.strstart = num2;
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				if (this.strstart - this.block_start >= this.w_size - Deflate.MIN_LOOKAHEAD)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_D7:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush != 4)
				{
					return 0;
				}
				return 2;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000C7AE File Offset: 0x0000B7AE
		internal void _tr_stored_block(int buf, int stored_len, bool eof)
		{
			this.send_bits(eof ? 1 : 0, 3);
			this.copy_block(buf, stored_len, true);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000C7C8 File Offset: 0x0000B7C8
		internal void _tr_flush_block(int buf, int stored_len, bool eof)
		{
			int num = 0;
			int num2;
			int num3;
			if (this.level > 0)
			{
				if (this.data_type == 2)
				{
					this.set_data_type();
				}
				this.l_desc.build_tree(this);
				this.d_desc.build_tree(this);
				num = this.build_bl_tree();
				num2 = SupportClass.URShift(this.opt_len + 3 + 7, 3);
				num3 = SupportClass.URShift(this.static_len + 3 + 7, 3);
				if (num3 <= num2)
				{
					num2 = num3;
				}
			}
			else
			{
				num3 = (num2 = stored_len + 5);
			}
			if (stored_len + 4 <= num2 && buf != -1)
			{
				this._tr_stored_block(buf, stored_len, eof);
			}
			else if (num3 == num2)
			{
				this.send_bits(2 + (eof ? 1 : 0), 3);
				this.compress_block(StaticTree.static_ltree, StaticTree.static_dtree);
			}
			else
			{
				this.send_bits(4 + (eof ? 1 : 0), 3);
				this.send_all_trees(this.l_desc.max_code + 1, this.d_desc.max_code + 1, num + 1);
				this.compress_block(this.dyn_ltree, this.dyn_dtree);
			}
			this.init_block();
			if (eof)
			{
				this.bi_windup();
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000C8D0 File Offset: 0x0000B8D0
		internal void fill_window()
		{
			for (;;)
			{
				int num = this.window_size - this.lookahead - this.strstart;
				int num2;
				if (num == 0 && this.strstart == 0 && this.lookahead == 0)
				{
					num = this.w_size;
				}
				else if (num == -1)
				{
					num--;
				}
				else if (this.strstart >= this.w_size + this.w_size - Deflate.MIN_LOOKAHEAD)
				{
					Array.Copy(this.window, this.w_size, this.window, 0, this.w_size);
					this.match_start -= this.w_size;
					this.strstart -= this.w_size;
					this.block_start -= this.w_size;
					num2 = this.hash_size;
					int num3 = num2;
					do
					{
						int num4 = (int)this.head[--num3] & 65535;
						this.head[num3] = (short)((num4 >= this.w_size) ? (num4 - this.w_size) : 0);
					}
					while (--num2 != 0);
					num2 = this.w_size;
					num3 = num2;
					do
					{
						int num4 = (int)this.prev[--num3] & 65535;
						this.prev[num3] = (short)((num4 >= this.w_size) ? (num4 - this.w_size) : 0);
					}
					while (--num2 != 0);
					num += this.w_size;
				}
				if (this.strm.avail_in == 0)
				{
					break;
				}
				num2 = this.strm.read_buf(this.window, this.strstart + this.lookahead, num);
				this.lookahead += num2;
				if (this.lookahead >= 3)
				{
					this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask);
				}
				if (this.lookahead >= Deflate.MIN_LOOKAHEAD || this.strm.avail_in == 0)
				{
					return;
				}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000CACC File Offset: 0x0000BACC
		internal int deflate_fast(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < Deflate.MIN_LOOKAHEAD)
				{
					this.fill_window();
					if (this.lookahead < Deflate.MIN_LOOKAHEAD && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_2C6;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
					num = ((int)this.head[this.ins_h] & 65535);
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				if ((long)num != 0L && (this.strstart - num & 65535) <= this.w_size - Deflate.MIN_LOOKAHEAD && this.strategy != 2)
				{
					this.match_length = this.longest_match(num);
				}
				bool flag;
				if (this.match_length >= 3)
				{
					flag = this._tr_tally(this.strstart - this.match_start, this.match_length - 3);
					this.lookahead -= this.match_length;
					if (this.match_length <= this.max_lazy_match && this.lookahead >= 3)
					{
						this.match_length--;
						do
						{
							this.strstart++;
							this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
							num = ((int)this.head[this.ins_h] & 65535);
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
						while (--this.match_length != 0);
						this.strstart++;
					}
					else
					{
						this.strstart += this.match_length;
						this.match_length = 0;
						this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
						this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask);
					}
				}
				else
				{
					flag = this._tr_tally(0, (int)(this.window[this.strstart] & byte.MaxValue));
					this.lookahead--;
					this.strstart++;
				}
				if (flag)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_2C6:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000CDC8 File Offset: 0x0000BDC8
		internal int deflate_slow(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < Deflate.MIN_LOOKAHEAD)
				{
					this.fill_window();
					if (this.lookahead < Deflate.MIN_LOOKAHEAD && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto IL_325;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
					num = ((int)this.head[this.ins_h] & 65535);
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				this.prev_length = this.match_length;
				this.prev_match = this.match_start;
				this.match_length = 2;
				if (num != 0 && this.prev_length < this.max_lazy_match && (this.strstart - num & 65535) <= this.w_size - Deflate.MIN_LOOKAHEAD)
				{
					if (this.strategy != 2)
					{
						this.match_length = this.longest_match(num);
					}
					if (this.match_length <= 5 && (this.strategy == 1 || (this.match_length == 3 && this.strstart - this.match_start > 4096)))
					{
						this.match_length = 2;
					}
				}
				if (this.prev_length >= 3 && this.match_length <= this.prev_length)
				{
					int num2 = this.strstart + this.lookahead - 3;
					bool flag = this._tr_tally(this.strstart - 1 - this.prev_match, this.prev_length - 3);
					this.lookahead -= this.prev_length - 1;
					this.prev_length -= 2;
					do
					{
						if (++this.strstart <= num2)
						{
							this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
							num = ((int)this.head[this.ins_h] & 65535);
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
					}
					while (--this.prev_length != 0);
					this.match_available = 0;
					this.match_length = 2;
					this.strstart++;
					if (flag)
					{
						this.flush_block_only(false);
						if (this.strm.avail_out == 0)
						{
							return 0;
						}
					}
				}
				else if (this.match_available != 0)
				{
					bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
					if (flag)
					{
						this.flush_block_only(false);
					}
					this.strstart++;
					this.lookahead--;
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				else
				{
					this.match_available = 1;
					this.strstart++;
					this.lookahead--;
				}
			}
			return 0;
			IL_325:
			if (this.match_available != 0)
			{
				bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
				this.match_available = 0;
			}
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				if (flush == 4)
				{
					return 2;
				}
				return 0;
			}
			else
			{
				if (flush != 4)
				{
					return 1;
				}
				return 3;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000D14C File Offset: 0x0000C14C
		internal int longest_match(int cur_match)
		{
			int num = this.max_chain_length;
			int num2 = this.strstart;
			int num3 = this.prev_length;
			int num4 = (this.strstart > this.w_size - Deflate.MIN_LOOKAHEAD) ? (this.strstart - (this.w_size - Deflate.MIN_LOOKAHEAD)) : 0;
			int num5 = this.nice_match;
			int num6 = this.w_mask;
			int num7 = this.strstart + 258;
			byte b = this.window[num2 + num3 - 1];
			byte b2 = this.window[num2 + num3];
			if (this.prev_length >= this.good_match)
			{
				num >>= 2;
			}
			if (num5 > this.lookahead)
			{
				num5 = this.lookahead;
			}
			do
			{
				int num8 = cur_match;
				if (this.window[num8 + num3] == b2 && this.window[num8 + num3 - 1] == b && this.window[num8] == this.window[num2] && this.window[++num8] == this.window[num2 + 1])
				{
					num2 += 2;
					num8++;
					while (this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && num2 < num7)
					{
					}
					int num9 = 258 - (num7 - num2);
					num2 = num7 - 258;
					if (num9 > num3)
					{
						this.match_start = cur_match;
						num3 = num9;
						if (num9 >= num5)
						{
							break;
						}
						b = this.window[num2 + num3 - 1];
						b2 = this.window[num2 + num3];
					}
				}
			}
			while ((cur_match = ((int)this.prev[cur_match & num6] & 65535)) > num4 && --num != 0);
			if (num3 <= this.lookahead)
			{
				return num3;
			}
			return this.lookahead;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000D3B3 File Offset: 0x0000C3B3
		internal int deflateInit(ZStream strm, int level, int bits)
		{
			return this.deflateInit2(strm, level, 8, bits, 8, 0);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000D3C1 File Offset: 0x0000C3C1
		internal int deflateInit(ZStream strm, int level)
		{
			return this.deflateInit(strm, level, 15);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000D3D0 File Offset: 0x0000C3D0
		internal int deflateInit2(ZStream strm, int level, int method, int windowBits, int memLevel, int strategy)
		{
			int num = 0;
			strm.msg = null;
			if (level == -1)
			{
				level = 6;
			}
			if (windowBits < 0)
			{
				num = 1;
				windowBits = -windowBits;
			}
			if (memLevel < 1 || memLevel > 9 || method != 8 || windowBits < 9 || windowBits > 15 || level < 0 || level > 9 || strategy < 0 || strategy > 2)
			{
				return -2;
			}
			strm.dstate = this;
			this.noheader = num;
			this.w_bits = windowBits;
			this.w_size = 1 << this.w_bits;
			this.w_mask = this.w_size - 1;
			this.hash_bits = memLevel + 7;
			this.hash_size = 1 << this.hash_bits;
			this.hash_mask = this.hash_size - 1;
			this.hash_shift = (this.hash_bits + 3 - 1) / 3;
			this.window = new byte[this.w_size * 2];
			this.prev = new short[this.w_size];
			this.head = new short[this.hash_size];
			this.lit_bufsize = 1 << memLevel + 6;
			this.pending_buf = new byte[this.lit_bufsize * 4];
			this.pending_buf_size = this.lit_bufsize * 4;
			this.d_buf = this.lit_bufsize / 2;
			this.l_buf = 3 * this.lit_bufsize;
			this.level = level;
			this.strategy = strategy;
			this.method = (byte)method;
			return this.deflateReset(strm);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000D53C File Offset: 0x0000C53C
		internal int deflateReset(ZStream strm)
		{
			strm.total_in = (strm.total_out = 0L);
			strm.msg = null;
			strm.data_type = 2;
			this.pending = 0;
			this.pending_out = 0;
			if (this.noheader < 0)
			{
				this.noheader = 0;
			}
			this.status = ((this.noheader != 0) ? 113 : 42);
			strm.adler = strm._adler.adler32(0L, null, 0, 0);
			this.last_flush = 0;
			this.tr_init();
			this.lm_init();
			return 0;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000D5C4 File Offset: 0x0000C5C4
		internal int deflateEnd()
		{
			if (this.status != 42 && this.status != 113 && this.status != 666)
			{
				return -2;
			}
			this.pending_buf = null;
			this.head = null;
			this.prev = null;
			this.window = null;
			if (this.status != 113)
			{
				return 0;
			}
			return -3;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000D620 File Offset: 0x0000C620
		internal int deflateParams(ZStream strm, int _level, int _strategy)
		{
			int result = 0;
			if (_level == -1)
			{
				_level = 6;
			}
			if (_level < 0 || _level > 9 || _strategy < 0 || _strategy > 2)
			{
				return -2;
			}
			if (Deflate.config_table[this.level].func != Deflate.config_table[_level].func && strm.total_in != 0L)
			{
				result = strm.deflate(1);
			}
			if (this.level != _level)
			{
				this.level = _level;
				this.max_lazy_match = Deflate.config_table[this.level].max_lazy;
				this.good_match = Deflate.config_table[this.level].good_length;
				this.nice_match = Deflate.config_table[this.level].nice_length;
				this.max_chain_length = Deflate.config_table[this.level].max_chain;
			}
			this.strategy = _strategy;
			return result;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000D6F0 File Offset: 0x0000C6F0
		internal int deflateSetDictionary(ZStream strm, byte[] dictionary, int dictLength)
		{
			int num = dictLength;
			int sourceIndex = 0;
			if (dictionary == null || this.status != 42)
			{
				return -2;
			}
			strm.adler = strm._adler.adler32(strm.adler, dictionary, 0, dictLength);
			if (num < 3)
			{
				return 0;
			}
			if (num > this.w_size - Deflate.MIN_LOOKAHEAD)
			{
				num = this.w_size - Deflate.MIN_LOOKAHEAD;
				sourceIndex = dictLength - num;
			}
			Array.Copy(dictionary, sourceIndex, this.window, 0, num);
			this.strstart = num;
			this.block_start = num;
			this.ins_h = (int)(this.window[0] & byte.MaxValue);
			this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[1] & byte.MaxValue)) & this.hash_mask);
			for (int i = 0; i <= num - 3; i++)
			{
				this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[i + 2] & byte.MaxValue)) & this.hash_mask);
				this.prev[i & this.w_mask] = this.head[this.ins_h];
				this.head[this.ins_h] = (short)i;
			}
			return 0;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000D818 File Offset: 0x0000C818
		internal int deflate(ZStream strm, int flush)
		{
			if (flush > 4 || flush < 0)
			{
				return -2;
			}
			if (strm.next_out == null || (strm.next_in == null && strm.avail_in != 0) || (this.status == 666 && flush != 4))
			{
				strm.msg = Deflate.z_errmsg[4];
				return -2;
			}
			if (strm.avail_out == 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			this.strm = strm;
			int num = this.last_flush;
			this.last_flush = flush;
			if (this.status == 42)
			{
				int num2 = 8 + (this.w_bits - 8 << 4) << 8;
				int num3 = (this.level - 1 & 255) >> 1;
				if (num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if (this.strstart != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.status = 113;
				this.putShortMSB(num2);
				if (this.strstart != 0)
				{
					this.putShortMSB((int)SupportClass.URShift(strm.adler, 16));
					this.putShortMSB((int)(strm.adler & 65535L));
				}
				strm.adler = strm._adler.adler32(0L, null, 0, 0);
			}
			if (this.pending != 0)
			{
				strm.flush_pending();
				if (strm.avail_out == 0)
				{
					this.last_flush = -1;
					return 0;
				}
			}
			else if (strm.avail_in == 0 && flush <= num && flush != 4)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (this.status == 666 && strm.avail_in != 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (strm.avail_in != 0 || this.lookahead != 0 || (flush != 0 && this.status != 666))
			{
				int num4 = -1;
				switch (Deflate.config_table[this.level].func)
				{
				case 0:
					num4 = this.deflate_stored(flush);
					break;
				case 1:
					num4 = this.deflate_fast(flush);
					break;
				case 2:
					num4 = this.deflate_slow(flush);
					break;
				}
				if (num4 == 2 || num4 == 3)
				{
					this.status = 666;
				}
				if (num4 == 0 || num4 == 2)
				{
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
					}
					return 0;
				}
				if (num4 == 1)
				{
					if (flush == 1)
					{
						this._tr_align();
					}
					else
					{
						this._tr_stored_block(0, 0, false);
						if (flush == 3)
						{
							for (int i = 0; i < this.hash_size; i++)
							{
								this.head[i] = 0;
							}
						}
					}
					strm.flush_pending();
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
						return 0;
					}
				}
			}
			if (flush != 4)
			{
				return 0;
			}
			if (this.noheader != 0)
			{
				return 1;
			}
			this.putShortMSB((int)SupportClass.URShift(strm.adler, 16));
			this.putShortMSB((int)(strm.adler & 65535L));
			strm.flush_pending();
			this.noheader = -1;
			if (this.pending == 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000DADC File Offset: 0x0000CADC
		static Deflate()
		{
			Deflate.config_table = new Deflate.Config[10];
			Deflate.config_table[0] = new Deflate.Config(0, 0, 0, 0, 0);
			Deflate.config_table[1] = new Deflate.Config(4, 4, 8, 4, 1);
			Deflate.config_table[2] = new Deflate.Config(4, 5, 16, 8, 1);
			Deflate.config_table[3] = new Deflate.Config(4, 6, 32, 32, 1);
			Deflate.config_table[4] = new Deflate.Config(4, 4, 16, 16, 2);
			Deflate.config_table[5] = new Deflate.Config(8, 16, 32, 32, 2);
			Deflate.config_table[6] = new Deflate.Config(8, 16, 128, 128, 2);
			Deflate.config_table[7] = new Deflate.Config(8, 32, 128, 256, 2);
			Deflate.config_table[8] = new Deflate.Config(32, 128, 258, 1024, 2);
			Deflate.config_table[9] = new Deflate.Config(32, 258, 258, 4096, 2);
		}

		// Token: 0x0400012B RID: 299
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x0400012C RID: 300
		private const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x0400012D RID: 301
		private const int MAX_WBITS = 15;

		// Token: 0x0400012E RID: 302
		private const int DEF_MEM_LEVEL = 8;

		// Token: 0x0400012F RID: 303
		private const int STORED = 0;

		// Token: 0x04000130 RID: 304
		private const int FAST = 1;

		// Token: 0x04000131 RID: 305
		private const int SLOW = 2;

		// Token: 0x04000132 RID: 306
		private const int NeedMore = 0;

		// Token: 0x04000133 RID: 307
		private const int BlockDone = 1;

		// Token: 0x04000134 RID: 308
		private const int FinishStarted = 2;

		// Token: 0x04000135 RID: 309
		private const int FinishDone = 3;

		// Token: 0x04000136 RID: 310
		private const int PRESET_DICT = 32;

		// Token: 0x04000137 RID: 311
		private const int Z_FILTERED = 1;

		// Token: 0x04000138 RID: 312
		private const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x04000139 RID: 313
		private const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x0400013A RID: 314
		private const int Z_NO_FLUSH = 0;

		// Token: 0x0400013B RID: 315
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x0400013C RID: 316
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x0400013D RID: 317
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x0400013E RID: 318
		private const int Z_FINISH = 4;

		// Token: 0x0400013F RID: 319
		private const int Z_OK = 0;

		// Token: 0x04000140 RID: 320
		private const int Z_STREAM_END = 1;

		// Token: 0x04000141 RID: 321
		private const int Z_NEED_DICT = 2;

		// Token: 0x04000142 RID: 322
		private const int Z_ERRNO = -1;

		// Token: 0x04000143 RID: 323
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x04000144 RID: 324
		private const int Z_DATA_ERROR = -3;

		// Token: 0x04000145 RID: 325
		private const int Z_MEM_ERROR = -4;

		// Token: 0x04000146 RID: 326
		private const int Z_BUF_ERROR = -5;

		// Token: 0x04000147 RID: 327
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x04000148 RID: 328
		private const int INIT_STATE = 42;

		// Token: 0x04000149 RID: 329
		private const int BUSY_STATE = 113;

		// Token: 0x0400014A RID: 330
		private const int FINISH_STATE = 666;

		// Token: 0x0400014B RID: 331
		private const int Z_DEFLATED = 8;

		// Token: 0x0400014C RID: 332
		private const int STORED_BLOCK = 0;

		// Token: 0x0400014D RID: 333
		private const int STATIC_TREES = 1;

		// Token: 0x0400014E RID: 334
		private const int DYN_TREES = 2;

		// Token: 0x0400014F RID: 335
		private const int Z_BINARY = 0;

		// Token: 0x04000150 RID: 336
		private const int Z_ASCII = 1;

		// Token: 0x04000151 RID: 337
		private const int Z_UNKNOWN = 2;

		// Token: 0x04000152 RID: 338
		private const int Buf_size = 16;

		// Token: 0x04000153 RID: 339
		private const int REP_3_6 = 16;

		// Token: 0x04000154 RID: 340
		private const int REPZ_3_10 = 17;

		// Token: 0x04000155 RID: 341
		private const int REPZ_11_138 = 18;

		// Token: 0x04000156 RID: 342
		private const int MIN_MATCH = 3;

		// Token: 0x04000157 RID: 343
		private const int MAX_MATCH = 258;

		// Token: 0x04000158 RID: 344
		private const int MAX_BITS = 15;

		// Token: 0x04000159 RID: 345
		private const int D_CODES = 30;

		// Token: 0x0400015A RID: 346
		private const int BL_CODES = 19;

		// Token: 0x0400015B RID: 347
		private const int LENGTH_CODES = 29;

		// Token: 0x0400015C RID: 348
		private const int LITERALS = 256;

		// Token: 0x0400015D RID: 349
		private const int END_BLOCK = 256;

		// Token: 0x0400015E RID: 350
		private static Deflate.Config[] config_table;

		// Token: 0x0400015F RID: 351
		private static readonly string[] z_errmsg = new string[]
		{
			"need dictionary",
			"stream end",
			"",
			"file error",
			"stream error",
			"data error",
			"insufficient memory",
			"buffer error",
			"incompatible version",
			""
		};

		// Token: 0x04000160 RID: 352
		private static readonly int MIN_LOOKAHEAD = 262;

		// Token: 0x04000161 RID: 353
		private static readonly int L_CODES = 286;

		// Token: 0x04000162 RID: 354
		private static readonly int HEAP_SIZE = 2 * Deflate.L_CODES + 1;

		// Token: 0x04000163 RID: 355
		internal ZStream strm;

		// Token: 0x04000164 RID: 356
		internal int status;

		// Token: 0x04000165 RID: 357
		internal byte[] pending_buf;

		// Token: 0x04000166 RID: 358
		internal int pending_buf_size;

		// Token: 0x04000167 RID: 359
		internal int pending_out;

		// Token: 0x04000168 RID: 360
		internal int pending;

		// Token: 0x04000169 RID: 361
		internal int noheader;

		// Token: 0x0400016A RID: 362
		internal byte data_type;

		// Token: 0x0400016B RID: 363
		internal byte method;

		// Token: 0x0400016C RID: 364
		internal int last_flush;

		// Token: 0x0400016D RID: 365
		internal int w_size;

		// Token: 0x0400016E RID: 366
		internal int w_bits;

		// Token: 0x0400016F RID: 367
		internal int w_mask;

		// Token: 0x04000170 RID: 368
		internal byte[] window;

		// Token: 0x04000171 RID: 369
		internal int window_size;

		// Token: 0x04000172 RID: 370
		internal short[] prev;

		// Token: 0x04000173 RID: 371
		internal short[] head;

		// Token: 0x04000174 RID: 372
		internal int ins_h;

		// Token: 0x04000175 RID: 373
		internal int hash_size;

		// Token: 0x04000176 RID: 374
		internal int hash_bits;

		// Token: 0x04000177 RID: 375
		internal int hash_mask;

		// Token: 0x04000178 RID: 376
		internal int hash_shift;

		// Token: 0x04000179 RID: 377
		internal int block_start;

		// Token: 0x0400017A RID: 378
		internal int match_length;

		// Token: 0x0400017B RID: 379
		internal int prev_match;

		// Token: 0x0400017C RID: 380
		internal int match_available;

		// Token: 0x0400017D RID: 381
		internal int strstart;

		// Token: 0x0400017E RID: 382
		internal int match_start;

		// Token: 0x0400017F RID: 383
		internal int lookahead;

		// Token: 0x04000180 RID: 384
		internal int prev_length;

		// Token: 0x04000181 RID: 385
		internal int max_chain_length;

		// Token: 0x04000182 RID: 386
		internal int max_lazy_match;

		// Token: 0x04000183 RID: 387
		internal int level;

		// Token: 0x04000184 RID: 388
		internal int strategy;

		// Token: 0x04000185 RID: 389
		internal int good_match;

		// Token: 0x04000186 RID: 390
		internal int nice_match;

		// Token: 0x04000187 RID: 391
		internal short[] dyn_ltree;

		// Token: 0x04000188 RID: 392
		internal short[] dyn_dtree;

		// Token: 0x04000189 RID: 393
		internal short[] bl_tree;

		// Token: 0x0400018A RID: 394
		internal Tree l_desc = new Tree();

		// Token: 0x0400018B RID: 395
		internal Tree d_desc = new Tree();

		// Token: 0x0400018C RID: 396
		internal Tree bl_desc = new Tree();

		// Token: 0x0400018D RID: 397
		internal short[] bl_count = new short[16];

		// Token: 0x0400018E RID: 398
		internal int[] heap = new int[2 * Deflate.L_CODES + 1];

		// Token: 0x0400018F RID: 399
		internal int heap_len;

		// Token: 0x04000190 RID: 400
		internal int heap_max;

		// Token: 0x04000191 RID: 401
		internal byte[] depth = new byte[2 * Deflate.L_CODES + 1];

		// Token: 0x04000192 RID: 402
		internal int l_buf;

		// Token: 0x04000193 RID: 403
		internal int lit_bufsize;

		// Token: 0x04000194 RID: 404
		internal int last_lit;

		// Token: 0x04000195 RID: 405
		internal int d_buf;

		// Token: 0x04000196 RID: 406
		internal int opt_len;

		// Token: 0x04000197 RID: 407
		internal int static_len;

		// Token: 0x04000198 RID: 408
		internal int matches;

		// Token: 0x04000199 RID: 409
		internal int last_eob_len;

		// Token: 0x0400019A RID: 410
		internal short bi_buf;

		// Token: 0x0400019B RID: 411
		internal int bi_valid;

		// Token: 0x02000023 RID: 35
		internal class Config
		{
			// Token: 0x060001CC RID: 460 RVA: 0x0000DC55 File Offset: 0x0000CC55
			internal Config(int good_length, int max_lazy, int nice_length, int max_chain, int func)
			{
				this.good_length = good_length;
				this.max_lazy = max_lazy;
				this.nice_length = nice_length;
				this.max_chain = max_chain;
				this.func = func;
			}

			// Token: 0x0400019C RID: 412
			internal int good_length;

			// Token: 0x0400019D RID: 413
			internal int max_lazy;

			// Token: 0x0400019E RID: 414
			internal int nice_length;

			// Token: 0x0400019F RID: 415
			internal int max_chain;

			// Token: 0x040001A0 RID: 416
			internal int func;
		}
	}
}
