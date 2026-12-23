using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>Reads lines, key = value lists and CSV rows from UTF-8 text.</summary>
public class ByteReader
{
    private byte[] mBuffer;
    private int mOffset;
    private static BetterList<string> mTemp = new BetterList<string>();

    // 0xcd6548
    public ByteReader(byte[] bytes)
    {
        mBuffer = bytes;
    }

    // 0xcd6578
    public ByteReader(TextAsset asset)
    {
        mBuffer = asset.bytes;
    }

    // 0xcd65bc
    public bool canRead
    {
        get { return mBuffer != null && mOffset < mBuffer.Length; }
    }

    // 0xcd65e0
    private static string ReadLine(byte[] buffer, int start, int count)
    {
        return Encoding.UTF8.GetString(buffer, start, count);
    }

    // 0xcd6628
    public string ReadLine()
    {
        return ReadLine(true);
    }

    // 0xcd6630
    public string ReadLine(bool skipEmptyLines)
    {
        int max = mBuffer.Length;
        if (skipEmptyLines)
        {
            while (mOffset < max && mBuffer[mOffset] < 32)
            {
                mOffset++;
            }
        }
        int end = mOffset;
        if (end < max)
        {
            while (true)
            {
                if (end < max)
                {
                    int ch = mBuffer[end++];
                    if (ch != '\n' && ch != '\r')
                    {
                        continue;
                    }
                }
                else
                {
                    end++;
                }
                string line = ReadLine(mBuffer, mOffset, end - mOffset - 1);
                mOffset = end;
                return line;
            }
        }
        mOffset = max;
        return null;
    }

    // 0xcd6764
    public Dictionary<string, string> ReadDictionary()
    {
        Dictionary<string, string> dictionary = new Dictionary<string, string>();
        char[] separator = new char[] { '=' };
        while (canRead)
        {
            string line = ReadLine();
            if (line == null)
            {
                break;
            }
            if (line.StartsWith("//"))
            {
                continue;
            }
            string[] parts = line.Split(separator, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2)
            {
                string key = parts[0].Trim();
                dictionary[key] = parts[1].Trim().Replace("\\n", "\n");
            }
        }
        return dictionary;
    }

    // 0xcd6944
    public BetterList<string> ReadCSV()
    {
        mTemp.Clear();
        string line = "";
        bool insideQuotes = false;
        int wordStart = 0;
        while (canRead)
        {
            if (insideQuotes)
            {
                string nextLine = ReadLine(false);
                if (nextLine == null)
                {
                    return null;
                }
                line = line + "\n" + nextLine.Replace("\\n", "\n");
                wordStart++;
            }
            else
            {
                line = ReadLine(true);
                if (line == null)
                {
                    return null;
                }
                line = line.Replace("\\n", "\n");
                wordStart = 0;
            }
            int length = line.Length;
            for (int i = wordStart; i < length; i++)
            {
                char ch = line[i];
                if (ch == ',')
                {
                    if (!insideQuotes)
                    {
                        mTemp.Add(line.Substring(wordStart, i - wordStart));
                        wordStart = i + 1;
                    }
                }
                else if (ch == '"')
                {
                    if (insideQuotes)
                    {
                        if (i + 1 >= length)
                        {
                            mTemp.Add(line.Substring(wordStart, i - wordStart).Replace("\"\"", "\""));
                            return mTemp;
                        }
                        if (line[i + 1] != '"')
                        {
                            mTemp.Add(line.Substring(wordStart, i - wordStart));
                            insideQuotes = false;
                            if (line[i + 1] == ',')
                            {
                                i++;
                                wordStart = i + 1;
                            }
                        }
                        else
                        {
                            i++;
                        }
                    }
                    else
                    {
                        wordStart = i + 1;
                        insideQuotes = true;
                    }
                }
            }
            if (wordStart < line.Length)
            {
                if (insideQuotes)
                {
                    continue;
                }
                mTemp.Add(line.Substring(wordStart, line.Length - wordStart));
            }
            return mTemp;
        }
        return null;
    }
}
