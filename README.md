# TagSniffer

Small script I cooked up to ping me on discord when a tag on e621 gets new posts. This lets me get updates for artists and comics I'm following.



## Usage Guide



First, you need three things:

* Discord Bot Token
* e621 Username
* e621 API Key



\### Discord Bot Setup

* You'll create a discord bot \[https://discord.com/developers/applications](here). Sign in with discord and hit New Application up in the top right. Name it whatever you'd like.
* Once in the Overview of your application, click the Bot tab on the left side. Find `Message Content Intent` and enable it.
* Click the OAuth2 tab, under Scopes select `bot`, then under Bot Permissions select `Send Messages`, `Embed Links`, `Attach Files`, `Read Message History`, and `Use External Emojis`. At the bottom you'll see a Generated URL, copy that link and go to it in your browser. This will let you invite the bot to whatever server you'd like.
* Lastly, under the Bot tab once again, grab your Token. You'll have to hit Reset Token to get one for the first time. Copy this and save it somewhere temporary.



\### e621 Setup

* Create an e621 account if you haven't already.
* Go to the \[User Settings](https://e621.net/users/settings) and click Manage API Keys. 
* Click `Create API key` and give it a name, and an expiration date if you prefer.
* Save the Key it generates



\### Sniffer Setup

* Download the zip file from the \[Latest Release](https://github.com/EpsiRho/TagSniffer/releases).
* Unzip it to a folder of your choosing.
* Run the exe once, it will generate a new config file and close.
* Open the config file in any text editor and set the bot token and e621 login information saved from earlier.
* Run the exe again.
* Once the bot is online, in any channel the bot is in use `!help` to see the list of commands.
* `!AddTag` adds a tag to watch in the channel you're in. It takes a name and then anything after is the list of tags. Example: `!AddTag Zootopia zootopia rating:s`

