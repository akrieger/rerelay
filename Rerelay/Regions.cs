using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Rerelay
{
    internal class Region
    {
        internal string Name { get; init; }
        internal List<string> dcs { get; init; }
        internal Dictionary<string, List<string>> worldsForDc { get; init; }
        internal Dictionary<string, List<(string, List<Regex>)>> WorldRegexes { get; init; }

        internal Region(string name, Dictionary<string, List<(string, List<Regex>)>> worldRegexes)
        {
            Name = name;
            WorldRegexes = worldRegexes;

            dcs = WorldRegexes.Keys.ToList();
            worldsForDc = WorldRegexes.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.ConvertAll(tp => tp.Item1)
            );
        }
    };

    internal class Regions
    {
        private static (string, List<Regex>) RegexesFor(string world)
        {
            return (world, new List<Regex> { Constants.DefaultWorldRegexes.GetValueOrDefault(world)! });
        }

        internal static Region NA = new Region
        (
            name: "North America",
            worldRegexes: new Dictionary<string, List<(string, List<Regex>)>> {
            { "Aether", new List<(string, List<Regex>)> {
                RegexesFor("Adamantoise"),
                RegexesFor("Cactuar"),
                RegexesFor("Faerie"),
                RegexesFor("Gilgamesh"),
                RegexesFor("Jenova"),
                RegexesFor("Midgardsormr"),
                RegexesFor("Sargatanas"),
                RegexesFor("Siren"),
            } },
            { "Crystal", new List<(string, List<Regex>)> {
                RegexesFor("Balmung"),
                RegexesFor("Brynhildr"),
                RegexesFor("Coeurl"),
                RegexesFor("Diabolos"),
                RegexesFor("Goblin"),
                RegexesFor("Malboro"),
                RegexesFor("Mateus"),
                RegexesFor("Zalera"),
            } },
            { "Primal", new List<(string, List<Regex>)> {
                RegexesFor("Behemoth"),
                RegexesFor("Excalibur"),
                RegexesFor("Exodus"),
                RegexesFor("Famfrit"),
                RegexesFor("Hyperion"),
                RegexesFor("Lamia"),
                RegexesFor("Leviathan"),
                RegexesFor("Ultros"),
            } },
            { "Dynamis", new List<(string, List<Regex>)> {
                RegexesFor("Cuchulainn"),
                RegexesFor("Golem"),
                RegexesFor("Halicarnassus"),
                RegexesFor("Kraken"),
                RegexesFor("Maduin"),
                RegexesFor("Marilith"),
                RegexesFor("Rafflesia"),
                RegexesFor("Seraph"),
            } }
            }
        );

        internal static Region EU = new Region
        (
            name: "Europe",
            worldRegexes: new Dictionary<string, List<(string, List<Regex>)>> {
            {"Chaos", new List<(string, List<Regex>)>{
                RegexesFor("Cerberus"),
                RegexesFor("Louisoix"),
                RegexesFor("Moogle"),
                RegexesFor("Omega"),
                RegexesFor("Phantom"),
                RegexesFor("Ragnarok"),
                RegexesFor("Sagittarius"),
                RegexesFor("Spriggan"),
            } },
            {"Light", new List<(string, List<Regex>)>{
                RegexesFor("Alpha"),
                RegexesFor("Lich"),
                RegexesFor("Odin"),
                RegexesFor("Phoenix"),
                RegexesFor("Raiden"),
                RegexesFor("Shiva"),
                RegexesFor("Twintania"),
                RegexesFor("Zodiark"),
            } },
            }
        );

        internal static Region JP = new Region
        (
            name: "Japan",
            worldRegexes: new Dictionary<string, List<(string, List<Regex>)>> {
            {"Elemental", new List<(string, List<Regex>)>{
                RegexesFor("Aegis"),
                RegexesFor("Atomos"),
                RegexesFor("Carbuncle"),
                RegexesFor("Garuda"),
                RegexesFor("Gungnir"),
                RegexesFor("Kujata"),
                RegexesFor("Tonberry"),
                RegexesFor("Typhon"),
            } },
            {"Gaia", new List<(string, List<Regex>)>{
                RegexesFor("Alexander"),
                RegexesFor("Bahamut"),
                RegexesFor("Durandal"),
                RegexesFor("Fenrir"),
                RegexesFor("Ifrit"),
                RegexesFor("Ridill"),
                RegexesFor("Tiamat"),
                RegexesFor("Ultima"),
            } },
            {"Mana", new List<(string, List<Regex>)>{
                RegexesFor("Anima"),
                RegexesFor("Asura"),
                RegexesFor("Chocobo"),
                RegexesFor("Hades"),
                RegexesFor("Ixion"),
                RegexesFor("Masamune"),
                RegexesFor("Pandaemonium"),
                RegexesFor("Titan"),
            } },
            {"Meteor", new List<(string, List<Regex>)>{
                RegexesFor("Belias"),
                RegexesFor("Mandragora"),
                RegexesFor("Ramuh"),
                RegexesFor("Shinryu"),
                RegexesFor("Unicorn"),
                RegexesFor("Valefor"),
                RegexesFor("Yojimbo"),
                RegexesFor("Zeromus"),
            } },
            }
        );

        internal static Region OE = new Region
        (
            name: "Oceania",
            worldRegexes: new Dictionary<string, List<(string, List<Regex>)>> {
            {"Materia", new List<(string, List<Regex>)>{
                RegexesFor("Bismarck"),
                RegexesFor("Ravana"),
                RegexesFor("Sephirot"),
                RegexesFor("Sophia"),
                RegexesFor("Zurvan"),
            } },
            }
        );
    }
}
