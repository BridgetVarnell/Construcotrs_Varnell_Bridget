using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Construcotrs_Varnell_Bridget
{
    internal class Games
    {
        // Fields to stoer the title and genre of the game
        public string title, genre;
        // Constructor with optianal parameters
        //If no arguements are provided, default calues "Unknown Title" and "Casual" are used
        public Games (string titleParam = "Unknown Title", string genreParam = "Casual")
        {
            //Assign the parameter values to the class fields
            title = titleParam;
            genre = genreParam;
        }
    }
}
