# Week 13
Zeyad Alaoui created the Health Pack and Spawn Health script. 
Dalayne Herrera created the Safe Zone and Enemy script. 
Connor Pawelek created the dialogue script.

I used the Spawn Enemy script as a base to create the randomized spawns for the health pack. I had to adjust our health pack script from 2 weeks ago in order to make it work with this file. (It wasn't spawning or reading boundaries correctly.)
I added a custom tag for the health pack in order for the collison to activate, and simply followed with coroutine process to make the range of values random for its spawns.