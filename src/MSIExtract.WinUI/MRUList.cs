// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Globalization;

namespace MSIExtract;

/// <summary>
/// Represents a list of recently accessed files.
/// </summary>
public sealed class MRUList
{
    private Dictionary<string, DateTime> values = new();

    /// <summary>
    /// Gets the contents of the MRU list.
    /// </summary>
    public IEnumerable<Entry> Entries
    {
        get
        {
            Entry[] retval = new Entry[this.values.Count];

            int i = 0;
            foreach ((string path, DateTime stamp) in this.values)
            {
                retval[i++] = new Entry(path, stamp);
            }

            return retval;
        }
    }

    /// <summary>
    /// Adds a file to the list.
    /// </summary>
    /// <param name="path">
    /// The path to add to the list.
    /// </param>
    public void AddFile(string path)
    {
        string absolutePath = Path.GetFullPath(path);
        this.values[absolutePath] = DateTime.Now;
    }

    /// <summary>
    /// Removes a file from the list, if it is present.
    /// </summary>
    /// <param name="path">
    /// The path to remove.
    /// </param>
    public void RemoveFile(string path)
    {
        string absolutePath = Path.GetFullPath(path);
        this.values.Remove(absolutePath);
    }

    /// <summary>
    /// Removes all files from the list.
    /// </summary>
    public void Clear() => this.values.Clear();

    /// <summary>
    /// Writes the contents of the list to a file.
    /// </summary>
    /// <param name="cachePath">
    /// The path to the file to write.
    /// </param>
    public void WriteToCache(string cachePath)
    {
        string[] lines = new string[this.values.Count];

        int i = 0;
        foreach ((string path, DateTime lastUpdate) in this.values)
        {
            long stamp = lastUpdate.ToBinary();
            string stampString = stamp.ToString("D", CultureInfo.InvariantCulture);
            lines[i++] = path + "|" + stampString;
        }

        File.WriteAllLines(cachePath, lines);
    }

    /// <summary>
    /// Creates a new list from the contents of a file.
    /// </summary>
    /// <param name="cachePath">
    /// The path to the file to read.
    /// </param>
    /// <returns>
    /// A <see cref="MRULib"/> instance, or <see langword="null"/> if the file
    /// cannot be read or the contents cannot be parsed.
    /// </returns>
    public static MRUList? ReadFromCache(string cachePath)
    {
        try
        {
            string[] lines = File.ReadAllLines(cachePath);
            MRUList retval = new MRUList();

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                string path = parts[0];
                string stampString = parts[1];

                long stamp = long.Parse(stampString, CultureInfo.InvariantCulture);
                retval.values[path] = DateTime.FromBinary(stamp);
            }

            return retval;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Represents an entry in the MRU list.
    /// </summary>
    /// <param name="FilePath">
    /// A path to a file.
    /// </param>
    /// <param name="LastUpdate">
    /// The date at which time the file was last accessed.
    /// </param>
    public record Entry(string FilePath, DateTime LastUpdate);
}
