
![Logo](https://github.com/rizerty/OSSP/blob/main/Assets/OSSPbanner.png)


# Oral-Semantic Simulation Platform (OSSP)

A tool developed for the Grand Valley State University Simulation Center and released publicly for the benefit of the greater simulation learning community.

*This tool is not functional or actively being developed due to the deprecation of the Hugging Face Unity API (https://github.com/huggingface/unity-api) which this program is dependent upon. I may explore restoring this program to functionality in the future.*

### What is the OSSP?

The purpose of this project is to create and freely release a template for creating screen-based simulations of conversing with a "patient" or "client" which uses analytical AI (and *not* generative AI) tools to enable more intuitive and immersive methods of input than are traditional to many screen-based sims. 

Specifically, many screen-based simulators and especially those that are free/low-cost rely on students navigating extensive menus representing all possible speech and action, where this tool uses semantic analysis of student speech to allow to students to navigate the simulation by speaking to the virtual client/patient conversationally.

Our hope is that a wide audience of educators and other interested parties will be enabled to explore and apply simulation learning methodology through the use of this tool, which allows them to create their own simulations catered to their own content and audiences without needing to learn any code at all or subscribe to any commercial service.

### Features

OSSP strives to offer the features that educators may consider standard within screen-based simulation, in addition to more immersive and experimental features.

**Such 'standard' features which are present include:**

- Physical examination of patient

![](https://github.com/rizerty/OSSP/blob/main/Assets/AnatTrim.gif)

- Detailed 'case history' of patient

![](https://github.com/rizerty/OSSP/blob/main/Assets/HistoryTrim.gif)

- Dynamic hints which scaffold content and guide new students

- Simulation 'stages' that the user can progress through depending on what actions they take

**Experimental features are as follows:**

- Students navigate simulations by speaking naturally to patients rather than navigating  confusing menus as is typical for screen-based simulations. 

They are able to speak in their own natural vocabulary rather than using scripted commands, as student speech input is analyzed using the [Whisper-tiny](https://huggingface.co/openai/whisper-tiny) and [all-MiniLM-L6-v2](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2) AI model endpoints from [Hugging Face](https://huggingface.co/) for the underlying semantic meaning rather than using simple keyword matches.

**Simulations created using this tool can be built to run as browser-based, download-free experiences that deploy directly within Google Chrome and optionally within a SCORM-compliant LMS like Blackboard OR they can be built as local, offline apps for Windows or Mac.**

- There are no subscriptions associated with use of this tool or simulations created with it. Student speech transcription and semantic analysis *is* conducted by using public Hugging Face endpoints, however, and if your students are receiving "Endpoints unavailable, please re-record and send again" notifications too often - you may want to consider investing in your own private endpoints [here](https://ui.endpoints.huggingface.co/).

### Basic use

No coding is necessary to create a simulation using the OSSP but you must download and install [Unity](https://unity.com/), as OSSP runs out of a Unity scene.

Once Unity is downloaded and you have downloaded the contents of this repo, navigate to the Assets folder of your downloaded copy and open SamGreene in Unity.

![](https://github.com/rizerty/OSSP/blob/main/Assets/NavTrim.gif)

With this template scene open, all you need to do is select the Editor object and fill out a form which details things like:

- The question/statement that you want the simulator to notice students talking about
- What video or image to show when a certain question/statement idea is recognized
- How many points each question is worth
- What scaffolding hints to display and when/why
- What 'stage' each question/statement should be contained to (to ensure that 'Intro' content isn't shown during a 'Diagnosis' phase by an error, for example)

![](https://github.com/rizerty/OSSP/blob/main/Assets/EditTrim.gif)

With this details filled out, you simply click "Generate code", assign a couple of components, and build your app to web/desktop.

### Tutorials

*Placeholder*
