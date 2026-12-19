// InformationWindow's web view (WebViewObject on Android): one WKWebView over a part of Unity's view.
// The rect is in shares of the screen, from the top left.
#import <UIKit/UIKit.h>
#import <WebKit/WebKit.h>

extern "C" UIViewController* UnityGetGLViewController();

@interface RebuildWebDelegate : NSObject <WKNavigationDelegate>
@end

@implementation RebuildWebDelegate
- (void)fail:(WKWebView*)web error:(NSError*)error
{
    if (error.code == NSURLErrorCancelled) return; // another page was opened meanwhile
    NSLog(@"[Information] page failed: %@", error.localizedDescription);
    [web loadHTMLString:@"<html><head><meta name='viewport' content='width=device-width'></head>"
                         "<body style='font:17px -apple-system;text-align:center;margin-top:40%;color:#333'>"
                         "The page could not be loaded.<br>Please check your connection.</body></html>" baseURL:nil];
}
- (void)webView:(WKWebView*)web didFailProvisionalNavigation:(WKNavigation*)n withError:(NSError*)error { [self fail:web error:error]; }
- (void)webView:(WKWebView*)web didFailNavigation:(WKNavigation*)n withError:(NSError*)error { [self fail:web error:error]; }
- (void)webView:(WKWebView*)web didFinishNavigation:(WKNavigation*)n { NSLog(@"[Information] page loaded"); }
@end

static WKWebView* sWeb = nil;
static RebuildWebDelegate* sDelegate = nil;

extern "C" void RebuildWeb_Close()
{
    if (!sWeb) return;
    [sWeb stopLoading];
    sWeb.navigationDelegate = nil;
    [sWeb removeFromSuperview];
    sWeb = nil;
}

extern "C" void RebuildWeb_Open(const char* url, const char* html, float x, float y, float w, float h)
{
    RebuildWeb_Close();
    UIView* root = UnityGetGLViewController().view;
    CGSize s = root.bounds.size;
    if (!sDelegate) sDelegate = [RebuildWebDelegate new];
    // the pages name fonts iOS lacks and fell back to a serif; Android draws them all in its system sans
    WKWebViewConfiguration* config = [WKWebViewConfiguration new];
    [config.userContentController addUserScript:[[WKUserScript alloc]
        initWithSource:@"var s=document.createElement('style');s.textContent=\"body,body *:not(.slick-arrow):not(.slick-arrow *){font-family:-apple-system,'Hiragino Sans',sans-serif!important}\";document.documentElement.appendChild(s);"
         injectionTime:WKUserScriptInjectionTimeAtDocumentEnd forMainFrameOnly:YES]];
    sWeb = [[WKWebView alloc] initWithFrame:CGRectMake(x * s.width, y * s.height, w * s.width, h * s.height)
                              configuration:config];
    sWeb.navigationDelegate = sDelegate;
    sWeb.backgroundColor = UIColor.whiteColor;
    sWeb.overrideUserInterfaceStyle = UIUserInterfaceStyleLight; // the pages are black on white
    sWeb.scrollView.contentInsetAdjustmentBehavior = UIScrollViewContentInsetAdjustmentNever;
    [root addSubview:sWeb];
    if (html) [sWeb loadHTMLString:[NSString stringWithUTF8String:html] baseURL:nil];
    else if (url) [sWeb loadRequest:[NSURLRequest requestWithURL:[NSURL URLWithString:[NSString stringWithUTF8String:url]]]];
}

// test captures: Unity's screenshots don't show native views
extern "C" void RebuildWeb_Snapshot(const char* path)
{
    if (!sWeb) return;
    NSString* p = [NSString stringWithUTF8String:path];
    [sWeb takeSnapshotWithConfiguration:nil completionHandler:^(UIImage* image, NSError* error) {
        if (image) [UIImagePNGRepresentation(image) writeToFile:p atomically:YES];
    }];
}
