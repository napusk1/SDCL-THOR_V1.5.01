<%@ Application Language="C#" %>

<script runat="server">

    void Application_Start(object sender, EventArgs e) 
    {
         //Load Physical Path
        log4net.Config.DOMConfigurator.ConfigureAndWatch(new System.IO.FileInfo(@"D:\THOR\New\THOR_LOAN\log4net.xml"));
        log4net.ILog WebLog = log4net.LogManager.GetLogger("RollingFile");

        //Load from URL
        //WebRequest myWebRequest = WebRequest.Create("");
        //WebResponse myWebResponse = myWebRequest.GetResponse();
        //log4net.Config.DOMConfigurator.Configure(myWebResponse.GetResponseStream());

    }
    
    void Application_End(object sender, EventArgs e) 
    {
        //  Code that runs on application shutdown

    }
        
    void Application_Error(object sender, EventArgs e) 
    { 
        // Code that runs when an unhandled error occurs

    }

    void Session_Start(object sender, EventArgs e) 
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e) 
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }
       
</script>
