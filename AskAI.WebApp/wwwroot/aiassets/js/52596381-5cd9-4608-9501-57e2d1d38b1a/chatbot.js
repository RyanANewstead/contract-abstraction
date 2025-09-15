// trevor.js
function copyText(clickedElement, caller) {
    // Get the text from the clickedElement
    var text = document.getElementById(clickedElement).innerText;

    // Copy the text to the clipboard
    navigator.clipboard.writeText(text);

    //set the caller class to "fas fa-check" for 2 seconds
    caller.className = "fas fa-check trevcopy";
    setTimeout(function () {
        caller.className = "far fa-copy trevcopy";
    }, 2000);


}


function generateGUID() {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        var r = Math.random() * 16 | 0,
            v = c === 'x' ? r : (r & 0x3 | 0x8);
        return v.toString(16);
    });
}

// Check if the API key is provided
if (!apiKey) {
    // If 'apiKey' is missing, throw an error and terminate script execution
    throw new Error("API key is missing. Please provide the 'apiKey' parameter.");
}

var ConversationId;
var historyLoded = false;


document.addEventListener("DOMContentLoaded", function () {


    // CSS file references
    var cssLinks = [
        "https://localhost:7253/aiassets/css/cb-style.css",
        "https://localhost:7253/aiassets/css/rubik.css",
        "https://localhost:7253/aiassets/css/assistant.css",
        "https://use.fontawesome.com/releases/v5.15.3/css/all.css",
    ];

    // Load CSS files
    cssLinks.forEach(function (link) {
        var cssLink = document.createElement("link");
        cssLink.href = link;
        cssLink.rel = "stylesheet";
        document.head.appendChild(cssLink);
    });

    // Load JavaScript files
    function loadScript(url, callback) {
        var script = document.createElement("script");
        script.src = url;
        script.onload = callback; // Execute callback function when script is loaded
        document.head.appendChild(script);
    }

    var jsFiles = [
        "https://localhost:7253/aiassets/js/jquery-3.6.0.js",
        "https://localhost:7253/aiassets/js/bootstrap.min.js",
        "https://localhost:7253/aiassets/js/jquery-ui.js",
        "https://localhost:7253/aiassets/js/jquery.bootstrap.js",
        "https://localhost:7253/aiassets/js/jquery.min.js",
        "https://slickanalytics.russelldoig.com/dist/js/slickanalytics.js?id=05f7c343-7f5e-4ec7-f332-08dc7ba733a3"

    ];

    // jsFiles.forEach(loadScript);

    // Create and render HTML elements
    var chatBox = document.createElement("div");
    chatBox.className = "chat-box";
    chatBox.style.display = "none";
    chatBox.style.zIndex = "10000";

    var systemThemeIsDark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
    if (systemThemeIsDark) {
        chatBox.style.backgroundColor = "#343a40"; //sets dark mode background color
        chatBox.style.color = "white"; //sets dark mode text color
    }


    var chatBoxHeader = document.createElement("div");
    chatBoxHeader.className = "chat-box-header";
    var h3 = document.createElement("h3");
    h3.textContent = "Ask Russ - Windows";
    h3.style.color = "#26d07c";
    h3.style.fontSize = "1.75rem";
    h3.style.fontWeight = "500";
    // h3.style.fontFamily = "'Source Sans Pro', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol'";
    var headerBtnSet = document.createElement("div");
    headerBtnSet.className = "header-btn-set";
    var refreshBtn = document.createElement("i");
    refreshBtn.className = "fas fa-sync header-btn";
    refreshBtn.id = "cb-refresh";
    // refreshBtn.style.color = "black";
    refreshBtn.style.fontSize = "16px";
    var maximizeBtn = document.createElement("i");
    maximizeBtn.className = "fa fa-window-maximize header-btn";
    maximizeBtn.id = "cb-maximize";
    // maximizeBtn.style.color = "black";
    var closeBtn = document.createElement("i");
    closeBtn.className = "fa fa-times header-btn";
    closeBtn.id = "cb-close";
    // closeBtn.style.color = "black";
    headerBtnSet.appendChild(refreshBtn);

    if (window.innerWidth > 300) {
        headerBtnSet.appendChild(maximizeBtn);
    }
    headerBtnSet.appendChild(closeBtn);
    chatBoxHeader.appendChild(h3);
    chatBoxHeader.appendChild(headerBtnSet);



    var messagesDiv = document.createElement("div");
    messagesDiv.className = "messages";
    var messagesContainer = document.createElement("div");
    messagesContainer.id = "messages";
    var divTyping = document.createElement("div");
    divTyping.id = "divTyping";
    divTyping.style.display = "none";
    divTyping.style.padding = "0px";
    //divTyping.style.width = "50px";
    divTyping.className = ""; //was trevormessages
    var typingImage = document.createElement("img");
    typingImage.src = "https://localhost:7253/aiassets/img/typing.gif";
    typingImage.id = "imgTyping";
    typingImage.style.height = "50px";
    divTyping.appendChild(typingImage);
    messagesDiv.appendChild(messagesContainer);
    messagesDiv.appendChild(divTyping);

    var chatBoxFaq = document.createElement("div");
    chatBoxFaq.className = "chat-box-faq";

    var inputContainer = document.createElement("div");
    inputContainer.id = "input-container";
    var inputGroup = document.createElement("div");
    inputGroup.className = "input-group";
    var userMessageTextarea = document.createElement("textarea");
    userMessageTextarea.id = "userMessage";
    userMessageTextarea.className = "user-message";
    userMessageTextarea.style.outline = "none";
    userMessageTextarea.style.overflow = "hidden";
    userMessageTextarea.style.resize = "none";
    userMessageTextarea.style.padding = "10px !important";
    userMessageTextarea.style.lineHeight = "1 !important";
    userMessageTextarea.rows = "1";
    userMessageTextarea.cols = "50";
    userMessageTextarea.placeholder = "Type your message...";

   
    var divDisclaimer = document.createElement("div");
    divDisclaimer.id = "divDisclaimer";
    divDisclaimer.innerText="AI is awesome, believe everything, trust no one.";
    divDisclaimer.style.fontSize = "10px";
    divDisclaimer.style.textAlign = "center";
    
    

    var inputGroupAppend = document.createElement("div");
    inputGroupAppend.className = "input-group-append";
    var sendButton = document.createElement("button");
    sendButton.className = "btn btn-primary";
    sendButton.style.backgroundColor = "#26d07c";
    sendButton.style.minWidth = "10px";
    sendButton.style.height = "Auto";
    sendButton.style.border = "1px solid transparent";
    /*sendButton.onclick = callAjaxFunction;*/
    sendButton.onclick = function () {
        callAjaxFunction(false);  // Passing 'false' as a parameter
    };
    var sendIcon = document.createElement("i");
    sendIcon.className = "fas fa-paper-plane";
    sendButton.appendChild(sendIcon);
    inputGroupAppend.appendChild(sendButton);
    inputContainer.appendChild(divDisclaimer);
    inputGroup.appendChild(userMessageTextarea);
    inputGroup.appendChild(inputGroupAppend);
    inputContainer.appendChild(inputGroup);

    chatBox.appendChild(chatBoxHeader);
    //chatBox.appendChild(optionDiv);
    chatBox.appendChild(messagesDiv);
    chatBox.appendChild(chatBoxFaq);
    chatBox.appendChild(inputContainer);

    var cbPosition = document.createElement("div");
    cbPosition.className = "cb-position";
    cbPosition.id = "draggable";
    
    //keep it bottom right
    cbPosition.style.position = "fixed";
    cbPosition.style.right = "0";
    cbPosition.style.bottom = "45";

    var chatButton = document.createElement("div");
    chatButton.className = "chat-button";
    var assistantIcon = document.createElement("i");
    assistantIcon.className = "fa fa-comments assistant-icon";
    var label = document.createElement("label");
    label.style.cursor = "pointer";
    label.textContent = "Ask Russ - Windows";
    chatButton.appendChild(assistantIcon);
    chatButton.appendChild(label);
    cbPosition.appendChild(chatButton);

    document.body.appendChild(chatBox);
    document.body.appendChild(cbPosition);

    var cbMaximized = false;

    function copyText(clickedElement) {
        var text = clickedElement.parentNode.innerText;
        navigator.clipboard.writeText(text);
    }

    function callAjaxFunction(ignoreContent) {
        
        $("#divTyping").show();

        var userMessage = $("#userMessage").val();
        if(!ignoreContent){
            
            $("#userMessage").val("");

            $("#messages").append("<p class=mymessages>" + userMessage + "</p>");
        }
        scrollToBottom();

        if (localStorage.getItem('52596381-5cd9-4608-9501-57e2d1d38b1a') === null) {
            ConversationId = generateGUID();
            localStorage.setItem('52596381-5cd9-4608-9501-57e2d1d38b1a', ConversationId);
        } else {
            ConversationId = localStorage.getItem('52596381-5cd9-4608-9501-57e2d1d38b1a');
        }

        console.log("Running request for ConversationId: " + ConversationId);

        $.ajax({
            url: "https://localhost:7253/AI/Chat?handler=AddMessage",
            method: "POST",
            contentType: "application/json",
            // data: JSON.stringify($("#messages").html()),
            data: JSON.stringify({
                messages: $("#messages").text(),
                selectedOption: 'documents', //always documents
                aPiKey: apiKey,
                conversationId: ConversationId,
                lastMessage: userMessage,
                ignoreContent: ignoreContent
            }),
            success: function (startResponse) {
                var messageId = startResponse.messageId;
                if (messageId && messageId.trim() !== '') {
                    console.log("Succesfully started" + messageId);
                    var pollInterval = setInterval(function () {
                        $.ajax({
                            url: "https://localhost:7253/AI/Chat/?handler=MessageStream&MessageId=" + startResponse.messageId, // Replace with your actual URL
                            method: 'POST',
                            data: JSON.stringify({
                                messageId: startResponse.messageId,
                            }),
                            success: function (response) {
                                console.log("Polling stream status: " + response.streamStatus);

                                if (typeof response.messageStream !== 'undefined') {
                                    $("#divTyping").hide();
                                }
                                if ($("#" + startResponse.messageId).length) {
                                    $("#" + startResponse.messageId).html(response.messageStream);
                                } else {
                                    if (typeof response.messageStream !== 'undefined') {
                                        $("#messages").append("<div class=trevormessages id='" + startResponse.messageId + "'>" + response.messageStream + "<i class='far fa-copy trevcopy' onclick='copyText(\"" + startResponse.messageId + "\",this)'></i></div>");
                                    }
                                }
                                scrollToBottom();
                                if (response.streamStatus === 'Complete') {
                                    clearInterval(pollInterval);
                                    console.log("Stream is complete");
                                    $("#" + startResponse.messageId).html(response.messageStream + "<i class='far fa-copy trevcopy' onclick='copyText(\"" + startResponse.messageId + "\",this)'></i>");

                                }
                            }
                        });
                    }, 100);
                }
                else {
                    $("#messages").append("<p class=trevormessages>" + startResponse.message + "</p>");
                    $("#divTyping").hide();

                }

            },
            error: function (error) {
                $("#messages").append("<p class=trevormessages>Apologies, but OpenAI is having a problem connecting to your Documents or is offline. Please try again later.</p>");
                $("#divTyping").hide();
            }
        });

        var textarea = document.getElementById('userMessage');
        textarea.style.height = 'auto';
    }

    function htmlDecode(input) {
        var doc = new DOMParser().parseFromString(input, "text/html");
        return doc.documentElement.textContent;
    }

    function scrollToBottom() {
        var messagesDiv = $('.messages');
        messagesDiv.scrollTop(messagesDiv.prop('scrollHeight'));
    }

    function autoResize() {
        this.style.height = 'auto';
        this.style.height = this.scrollHeight + 'px';
    }
    $(document).ready(function () {
        var userMessageInput = document.getElementById("userMessage");
        
        userMessageInput.addEventListener("keydown", function (event) {
            if (event.key === "Enter") {
                if (event.ctrlKey) {
                    // If Ctrl + Enter is pressed, add a new line
                    var start = this.selectionStart;
                    var end = this.selectionEnd;
                    this.value = this.value.substring(0, start) + "\n" + this.value.substring(end);
                    this.selectionStart = this.selectionEnd = start + 1;
                    autoResize.call(this); // Call autoResize to adjust the height

                } else {
                    // If only Enter is pressed, prevent default and call the AJAX function
                    event.preventDefault();
                    callAjaxFunction(false);
                }
            }
        });

        $("#sendMessage").click(function () {
            callAjaxFunction(false);
        });

        var textarea = document.getElementById('userMessage');
        textarea.addEventListener('input', autoResize, false);

        function autoResize() {
            this.style.height = 'auto';
            this.style.height = this.scrollHeight + 'px';
        }


    });

    jsFiles.forEach(function (url) {
        loadScript(url, function () {
            $(".chat-button").draggable().click(function () {
                $('.chat-button').hide();
                $('.chat-box').show();

                if (historyLoded === false) {
                    if (localStorage.getItem('52596381-5cd9-4608-9501-57e2d1d38b1a') != null) {
                        ConversationId = localStorage.getItem('52596381-5cd9-4608-9501-57e2d1d38b1a');

                        $.ajax({
                            url: "https://localhost:7253/AI/Chat?handler=History",
                            method: "POST",
                            contentType: "application/json",
                            data: JSON.stringify({
                                conversationId: ConversationId,
                                aPiKey: apiKey
                            }),
                            success: function (response) {
                                console.log(response);
                                if (('reason' in response)) {
                                    if(response.reason === "No History"){
                                        if (typeof initialPrompt !== 'undefined' && initialPrompt != null && initialPrompt != "") {
                                            $("#messages").append("<p class=hiddenprompt>"+initialPrompt+"</p>");
                                        } else {
                                            $("#messages").append("<p class=hiddenprompt>Please introduce yourself and ask if you can be of any assistance.</p>");
                                        }
                                        callAjaxFunction(true);
                                        return;
                                    }
                                    $("#messages").append("<p class=trevormessages>" + response.response + "</p>");
                                    return;
                                }
                                if (response !== null && response.response && Array.isArray(response.response.$values)) {
                                    response.response.$values.forEach(item => {
                                        if (item.class === "trevormessages") {
                                            $("#messages").append("<div class=trevormessages id='" + item.messageId + "'>" + item.message + "<i class='far fa-copy trevcopy' onclick='copyText(\"" + item.messageId + "\",this)'></i></div>");
                                        } else {
                                            $("#messages").append('<div class="' + item.class + '">' + item.message + '</div>');
                                        }
                                    });
                                } else {
                                    if (typeof initialPrompt !== 'undefined' && initialPrompt != null && initialPrompt != "") {
                                        $("#messages").append("<p class=hiddenprompt>"+initialPrompt+"</p>");
                                    } else {
                                        $("#messages").append("<p class=hiddenprompt>Please introduce yourself and ask if you can be of any assistance.</p>");
                                    }
                                    callAjaxFunction(true);
                                }

                                scrollToBottom();

                            },
                            error: function (error) {
                                console.log(error);
                                $("#messages").append("<p class=trevormessages>Apologies, but OpenAI is having a problem connecting to your Documents or is offline. Please try again later.</p>");
                                $("#divTyping").hide();
                            }
                        });
                    }
                    else {
                        if (typeof initialPrompt !== 'undefined' && initialPrompt != null && initialPrompt != "") 
                        {
                            $("#messages").append("<p class=hiddenprompt>"+initialPrompt+"</p>");
                        }
                        else{
                            $("#messages").append("<p class=hiddenprompt>Please introduce yourself and ask if you can be of any assistance.</p>");
                        }
                        callAjaxFunction(true);
                    }

                    historyLoded = true;
                }
            });

            if (typeof focusAskAIOnLoad !== 'undefined' && focusAskAIOnLoad === true) {
                $(".chat-button").click();
            }

            if (typeof maximiseAskAIOnLoad !== 'undefined' && maximiseAskAIOnLoad === true) {
                $(".chat-button").click();
                cbMaximized = false;
                $('#cb-maximize').click();
            }

            function htmlDecode(input) {
                var doc = new DOMParser().parseFromString(input, "text/html");
                return doc.documentElement.textContent;
            }

            $('#cb-close').on('click', function () {
                $('.chat-button').show();
                $('.chat-box').hide();
            });
            $('#cb-refresh').off('click').on('click', function () {
                localStorage.removeItem('52596381-5cd9-4608-9501-57e2d1d38b1a');
                localStorage.setItem('52596381-5cd9-4608-9501-57e2d1d38b1a', generateGUID());
                $("#messages").html("");

                if (typeof initialPrompt !== 'undefined' && initialPrompt != null && initialPrompt != "") 
                {
                    $("#messages").append("<p class=hiddenprompt>"+initialPrompt+"</p>");
                }
                else{
                    $("#messages").append("<p class=hiddenprompt>Please introduce yourself and ask if you can be of any assistance.</p>");
                }
                
                console.log("Refreshed, new conversationId: " + localStorage.getItem('52596381-5cd9-4608-9501-57e2d1d38b1a'));
                callAjaxFunction(true);
            });
            $('#cb-maximize').off('click').on('click', function () {
                console.log("Maximize button clicked " + cbMaximized);
                if (cbMaximized === "true") {
                    $('.chat-box').css({
                        "width": "",
                        "height": "",
                    });
                    cbMaximized = "false";
                } else {
                    $('.chat-box').css({
                        "width": "calc(100% - 33px)",
                        "height": "calc(100% - 90px)"
                    });
                    cbMaximized = "true";
                }
            });

        });
    });
});

