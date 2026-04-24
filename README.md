# AI Chat Bot

## What is this project?
This is me trying to mess around with **free** ai models. 
  - I guess this counts as a super simple ai wrapper for c#.
  - The project was mostly just some classes for making http api calls. AI was just a good way of testing it.

## How to setup
I will give the most basic directions possible.

It is important to keep api keys private. This project does include a very simple way to stop accidental sharing. Gitignore! (Totally a great way to keep things secret.) Anyways, this file reads and trims a simple text file.

1. Create an api key with OpenRouter.

2. Create a file called "ApiKey.txt" in the folder with the program. Put your api key into the file. Make certain that the file is named correctly and is not accessible anywhere public.

3. In visual studio set the text file's **Build Action** to **Content**. Finally set the **Copy to Ouput Directory** to **Copy if newer**.
- This probally isn't safe for actual use, but it works just fine on a local device. The goal was a way for me to update this project without posting the api key to github, not good security.
- 
If this is all done correctly, when you run the program a simple terminal chat with a free ai will open.

## What if you want something else?
If you want to change the model to another one in OpenRouter, then change the model string on line 37.
- maybe I will make this easier and less hard coded another time, but I digress

If you want some other service than OpenRouter?
- idk, this project is mostly just a way to send api calls with c# so if you update the http request its probably possible.
- Important places:
  - change the uri on line 8,
  - and update the json (line 29) to what ever structure some other api call uses
  - you may also need to update how the messages are stored/sent
