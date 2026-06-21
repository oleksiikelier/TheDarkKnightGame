using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using TheDarkKnight.Objects;
using System.Threading;

namespace TheDarkKnight.Managers;

/// <summary>
///     File class for advanced file handling. Allows to parse csv, load multiple
///     game items via ContentManager and serialize/deserialize Json files.
/// </summary>
public static class FileManager
{
    private static readonly string OsPathAddition = Path.Combine(AppContext.BaseDirectory, "Content");

    static FileManager()
    {

    }

    /// <summary>
    /// Accepts a path to the folder with multiple textures atlases.
    /// </summary>
    /// <param name="contentManager">Content manager which is used in the game.</param>
    /// <param name="path"></param>
    /// <returns>Dictionary with pair (textureName, texture).</returns>
    public static Dictionary<string, FileBackedTexture2D> LoadLayeredTextures(ContentManager contentManager, string path)
    {
        Dictionary<string, FileBackedTexture2D> layeredTextures = new Dictionary<string, FileBackedTexture2D>();
        
        string[] files = GetFilesFromFolder(
            Path.Combine(OsPathAddition, path)
        );
        foreach (var file in files)
        {
            layeredTextures[file] = new FileBackedTexture2D(Path.Combine(path, file));
        }
        
        return layeredTextures;

    }
    
    
    /// <summary>
    ///     Allows to load several game items via the ContentManager. This method is generic,
    ///     which means that we can load any type of items like SoundEffect, Texture, etc.
    /// </summary>
    /// <param name="contentManager">Content manager which is used in the game.</param>
    /// <param name="path">Path to the folder with files.</param>
    /// <returns>Returns an array with game items (like SoundEffects, etc.)</returns>
    public static T[] LoadFiles<T>(ContentManager contentManager, string path) where T: IDisposable
    {
        string[] files = GetFilesFromFolder(
            Path.Combine(OsPathAddition, path)
            );

        var loadedFiles = new T[files.Length];
        for (var i = 0; i < files.Length; i++)
        {
            loadedFiles[i] = contentManager.Load<T>(Path.Combine(path, files[i]));
        }

        return loadedFiles;
    }

    /// <summary>
    ///     Parses csv file and stores it as an N x M matrix.
    /// </summary>
    /// <param name="path">Path to the csv file.</param>
    /// <returns>Returns N x M nested array of integers.</returns>
    public static int[,] ParseCsv(string path)
    {
        var lines = File.ReadLines(Path.Combine(OsPathAddition, path)).ToList();

        // Determine the dimensions of the 2D array, based on assumption
        // that every row has the same number of elements.
        int rowCount = lines.Count;
        int columnCount = lines.First().Split(',').Length;
        int[,] data = new int[rowCount, columnCount];

        for (int i = 0; i < rowCount; i++)
        {
            var row = lines[i].Split(',').Select(int.Parse).ToArray();

            for (int j = 0; j < columnCount; j++)
            {
                data[i, j] = row[j];
            }
        }

        return data;
    }

    /// <summary>
    ///     Serializes public class with public properties and writes it in JSON file.
    ///     This class is generic, which means it can accept any class.
    /// </summary>
    /// <param name="path">Location to store the file.</param>
    /// <param name="content">Public class with public properties.</param>
    public static void WriteAndSerialize<T>(string path, T content) where T: class
    {
        if (String.IsNullOrEmpty(path))
        {
            throw new ArgumentException("String is empty or null!");
        }

        // Get the directory path from the file path and check it exists. If it doesn't create the directory
        var directoryPath = Path.GetDirectoryName(path);
        if (directoryPath != null && !Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }
        
        if (!File.Exists(path))
        {
            File.Create(path).Dispose();
        }

        var jsonSettings = new JsonSerializerOptions(JsonSerializerDefaults.General);
        jsonSettings.IncludeFields = true;
        jsonSettings.MaxDepth = 128;
        // jsonSettings.WriteIndented = true;
        jsonSettings.PreferredObjectCreationHandling = System.Text.Json.Serialization.JsonObjectCreationHandling.Replace;
        jsonSettings.Converters.Add(new Array2DConverter());
        jsonSettings.Converters.Add(new ChestItemsConverter());
        
        File.WriteAllText(path, JsonSerializer.Serialize(content, jsonSettings));
    }

    /// <summary>
    ///     Deserializes public class with public properties and writes it in JSON file.
    ///     This class is generic, which means it can accept any class.
    /// </summary>
    /// <param name="path">Path to the JSON file.</param>
    /// <returns>Returns public class with public properties.</returns>
    public static T ReadAndDeserialize<T>(string path) where T: class
    {
        if (String.IsNullOrEmpty(path))
        {
            throw new ArgumentException("String is empty or null!");
        }

        var jsonSettings = new JsonSerializerOptions(JsonSerializerDefaults.General);
        jsonSettings.IncludeFields = true;
        jsonSettings.MaxDepth = 128;
        // jsonSettings.WriteIndented = true;
        jsonSettings.PreferredObjectCreationHandling = System.Text.Json.Serialization.JsonObjectCreationHandling.Replace;
        jsonSettings.Converters.Add(new Array2DConverter());
        jsonSettings.Converters.Add(new ChestItemsConverter());
        
        while (!IsFileReady(path)) {Thread.Sleep(10);}
        string contents = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(contents, jsonSettings);
    }
    
    /// <summary>
    ///     Check whether a File is fully written, needed as we maybe try read, before the write is finished.
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public static bool IsFileReady(string path)
    {
        // If the file can be opened for exclusive access it means that the file
        // is no longer locked by another process.
        try
        {
            using (FileStream inputStream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
                return inputStream.Length > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    ///         Returns an array of file names with or without extensions.
    /// </summary>
    /// <param name="pathToFolder">Folder with files.</param>
    /// <param name="withExtensions">If true return files with extensions, else without.</param>
    /// <returns>Array of strings with paths.</returns>
    private static string[] GetFilesFromFolder(string pathToFolder, bool withExtensions = false)
    {

        if (withExtensions)
        {
            return Directory.GetFiles(pathToFolder);
        }

        return Directory.GetFiles(pathToFolder)
            .Select(Path.GetFileNameWithoutExtension)
            .Select(x => x)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToArray();

    }

    public static bool DoesFileExist(string path) {
        return File.Exists(path);
    }
}