using Microsoft.Extensions.Options;
using PlaylistGenerator.Application;
using PlaylistGenerator.Application.Interfaces;
using PlaylistGenerator.Console;
using PlaylistGenerator.Infrastructure;

var extensions = new[] { ".mp3", ".flac", ".wav", ".ogg", ".m4a" };

// linux
var root = @"/media/ivan/music/mp3";
var output = @"/media/ivan/music/mp3/0-playlists/0-playlist-generator"; // pode virar config

// windows
// var root = @"E:\mp3";
// var output = @"E:\mp3\0-playlist-generator"; // pode virar config

var fileSystem = new PhysicalFileSystem();
var service = new PlaylistService(fileSystem, extensions);

service.Generate(root, output);

Console.WriteLine("Playlists geradas com sucesso.");