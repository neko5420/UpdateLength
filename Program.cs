using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UpdateLength
{
	internal class Program
	{
		static void Main(string[] args)
		{
			if (args.Length == 0)
			{
				Debug.WriteLine("Usage: UpdateLength <file>");
				return;
			}
			//Debug.WriteLine("exe=" + args[0]);
			//Debug.WriteLine("cs=" + args[1]);

			FileInfo file = new FileInfo(args[0]);
			//Debug.WriteLine("len=" + file.Length);
			bool debug_mode = false;
			if (args[0].IndexOf("debug", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				debug_mode = true;
			}

			// すべての行を読み込む
			string[] lines = File.ReadAllLines(args[1]);
			bool line_found = false;
			foreach (string line in lines)
			{
				if (line_found)
				{
					// Length=の行を置換
					int spos = line.IndexOf("=");
					int epos = line.IndexOf(";");
					int old_length = int.Parse(line.Substring(spos + 1, epos - spos - 1));
					if (old_length == file.Length)
					{
						// すでに置換されている場合は、以降の行は処理しない
						line_found = false;
						break;
					}
					string newLine = line.Substring(0, spos + 2) + file.Length + line.Substring(epos);
					//Debug.WriteLine("Replace: " + line + " -> " + newLine);
					int index = Array.IndexOf(lines, line);
					lines[index] = newLine;

					// すでに置換対象の行が見つかっている場合は、以降の行は処理しない
					break;
				}
				if (debug_mode)
				{
					if (line.StartsWith("#if DEBUG"))
					{
						line_found = true;
					}
				}
				else
				{
					if (line.StartsWith("#elif RELEASE"))
					{
						line_found = true;
					}
				}
			}

			// 変更されていたらファイルに上書き保存
			if (line_found)
			{
				File.WriteAllLines(args[1], lines);
			}
		}
	}
}
