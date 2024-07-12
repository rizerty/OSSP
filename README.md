
![Logo](https://github.com/rizerty/OSSP/blob/main/Assets/OSSPbanner.png)


# Oral-Semantic Simulation Platform (OSSP)

A tool developed for the Grand Valley State University Simulation Center and released publicly for the benefit of the greater simulation learning community.

### What is the OSSP?

The purpose of this project is to create and freely release a template for creating screen-based simulations of conversing with a "patient" or "client" which uses analytical AI (and *not* generative AI) tools to enable more intuitive and immersive methods of input than are traditional to many screen-based sims. 

Our hope is that a wide audience of educators and other interested parties will be enabled to explore and apply simulation learning methodology through the use of this tool, which allows them to create their own simulations catered to their own content and audiences without needing to learn any code at all or subscribe to any commercial service.

### Features

OSSP strives to offer the features that educators may consider standard within screen-based simulation, in addition to more immersive and experimental features.

Such 'standard' features which are present include:

- Physical examination of patient
![](https://github.com/rizerty/OSSP/blob/main/Assets/AnatTrim.gif)

- Detailed 'case history' of patient
![](https://github.com/rizerty/OSSP/blob/main/Assets/HistoryTrim.gif)

Experimental features are as follows:

- Students navigate simulations by speaking naturally to patients rather than navigating  confusing menus as is typical for screen-based simulations. 

They are able to speak in their own natural vocabulary rather than using scripted commands, as student speech input is analyzed using the [Whisper-tiny](https://huggingface.co/openai/whisper-tiny) and [all-MiniLM-L6-v2](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2) AI model endpoints from [Hugging Face](https://huggingface.co/) for the underlying semantic meaning rather than using simple keyword matches.
