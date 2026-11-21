using System;
using System.Collections.Generic;
using System.IO;

public class StarCollection
{
    private List<Star> _stars = new List<Star>();

    public List<Star> GetStars()
    {
        return _stars;
    }

    public void LoadFromCsv(string filePath)
    {
        _stars.Clear();
        string[] lines = File.ReadAllLines(filePath);

        // Skip header if it exists, assuming first line is header
        // If no header, remove the 'i' in 'lines.Skip(1)'
        foreach (string line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] values = line.Split(',');

            // Mapping based on the provided order:
            // id(0), hip(1), hd(2), hr(3), gl(4), bf(5), proper(6), ra(7), dec(8), 
            // dist(9), pmra(10), pmdec(11), rv(12), mag(13), absmag(14), spect(15), 
            // ci(16), x(17), y(18), z(19), vx(20), vy(21), vz(22), rarad(23), 
            // decrad(24), pmrarad(25), pmdecrad(26), bayer(27), flam(28), 
            // con(29), comp(30), comp_primary(31), base(32), lum(33), 
            // var(34), var_min(35), var_max(36)

            try
            {
                Star star = new Star
                {
                    Id = int.Parse(values[0]),
                    Name = values[3], // hr
                    Distance = double.Parse(values[9]), // dist
                    X = double.Parse(values[17]), // x
                    Y = double.Parse(values[18]), // y
                    Z = double.Parse(values[19]), // z
                    Magnitude = double.Parse(values[13]), // mag
                    Spect = values[15] // spect
                };

                _stars.Add(star);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing line: {ex.Message}");
            }
        }
    }
}
