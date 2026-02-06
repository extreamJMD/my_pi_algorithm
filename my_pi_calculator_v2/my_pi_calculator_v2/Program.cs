// See https://aka.ms/new-console-template for more information
using Microsoft.VisualBasic;
using Numerics;
using Numerics.NET;
Numerics.NET.License.Verify("54748-28932-20406-55594");

Console.WriteLine("Hello, World!");
Console.WriteLine("Hello, World!");


decimal x = new decimal(4);
decimal y = 0;
decimal diameter = x * 2;

int counter = 0;

decimal the_circle_eq = 0;
decimal radius = x*x;

decimal number_takeaway_add = new decimal(1);
bool switch_decimal = true;

decimal adding = 1;
decimal subtracting = 1;

bool switch_decimal_bigger = false;

decimal x_decrease_increment_number = 1;
int accuracy = 6;
double dp_decrese_x = 0.0000001;
decimal x_decrease_increment = new decimal(dp_decrese_x);//everytime you add a 0 accuracy goes uo by 2 digits.

int test = 0;

decimal cos_val = new decimal(0.9998476952);

decimal length_of_line_b = 0;

decimal x1 = x;

decimal y1 = 0;
decimal power;
decimal circ = 0;

while (x>-x_decrease_increment)
{




    if (the_circle_eq > radius)
    {

        y = y - number_takeaway_add;
        the_circle_eq = (x * x) + (y * y);//calc
        number_takeaway_add = number_takeaway_add / 10;
        //the_circle_eq = (x * x) + (y * y);//calc

    }
    // y = y - number_takeaway_add;




    while (the_circle_eq < radius)
    {

        // if (switch_decimal == true)
        //  {

        //    number_takeaway_add = number_takeaway_add / 10;
        //   switch_decimal = false;
        //   switch_decimal_bigger = true;

        // }
        //Console.WriteLine(number_takeaway_add);
        if (number_takeaway_add == Convert.ToDecimal(0.000000000000000000000000001))
        {

            test = Convert.ToInt32(Math.Round(the_circle_eq, 28)); 
        }


        y = y + number_takeaway_add;
        the_circle_eq = (x * x) + (y * y);//calc
                                          //  Console.WriteLine(y);
    }


    
    // number_takeaway_add = 1;


    if (the_circle_eq == radius || test == radius)
    {
        //Console.WriteLine(test);

        test = 0;
        length_of_line_b = DecimalMath.Sqrt(((x -x1)*(x-x1)+(y-y1)*(y-y1)));
        circ = circ + length_of_line_b;
        x1 = x;
        y1 = y;
        //decimal wow = the_circle_eq;
        //Console.WriteLine(test);
        //Console.WriteLine("x1 is " + x1);
        //Console.WriteLine("y1 is " + y1);
        Console.WriteLine(length_of_line_b);
        x = x - x_decrease_increment;

        //y = 1;
        number_takeaway_add = 1;

        the_circle_eq = (x * x) + (y * y);
        counter = counter + 1;
        //Console.WriteLine(counter);
    }

}


//Console.WriteLine(the_circle_eq);
//the_circle_eq = 0;

//Console.WriteLine(the_circle_eq);

Console.WriteLine(x);
circ = circ*4;
circ = circ / diameter;
Console.WriteLine(Math.Round(circ,accuracy,MidpointRounding.ToZero));
