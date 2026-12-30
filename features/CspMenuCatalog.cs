namespace PenRadial
{
    // 由 data/csp-commands.tsv 生成：CSP 快捷键设置里全部 925 个菜单命令。
    // 每行：命令ID|kind|分类路径|中文名|别名。
    public static class CspMenuCatalog
    {
        public const string Data = @"
filenew|advancedcommand|菜单命令/文件/新建|新建|新建,新建文件,新建画布,filenew,file,new
filenewfromclipboard|advancedcommand|菜单命令/文件/新建|从剪贴板新建|从剪贴板新建,剪切板新建,filenewfromclipboard,file,new
filenewfrommovie|advancedcommand|菜单命令/文件/新建|从影片新建|从影片新建,从视频新建,影片新建,filenewfrommovie,file,new
fileopen|advancedcommand|菜单命令/文件/打开与保存|打开|打开,打开文件,打开画布,fileopen,file,open
fileclose|advancedcommand|菜单命令/文件/打开与保存|关闭|关闭,关闭文件,关闭画布,fileclose,file,close
filesave|advancedcommand|菜单命令/文件/打开与保存|保存|保存,保存文件,保存画布,储存,filesave,file,save
filesaveas|advancedcommand|菜单命令/文件/打开与保存|另存为|另存为,另存为文件,另存为画布,另存新档,filesaveas,file,save
filesaveasproj|advancedcommand|菜单命令/文件/另存为|保存副本|保存副本,另存项目,保存项目,Save Duplicate,filesaveasproj,file,save
filesaveasbmp|advancedcommand|菜单命令/文件/另存为|另存为 BMP|另存为 BMP,filesaveasbmp,file,save
filesaveasjpg|advancedcommand|菜单命令/文件/另存为|另存为 JPEG|另存为 JPEG,filesaveasjpg,file,save
filesaveaspng|advancedcommand|菜单命令/文件/另存为|另存为 PNG|另存为 PNG,filesaveaspng,file,save
filesaveastif|advancedcommand|菜单命令/文件/另存为|另存为 TIFF|另存为 TIFF,filesaveastif,file,save
filesaveastga|advancedcommand|菜单命令/文件/另存为|另存为 Targa|另存为 Targa,filesaveastga,file,save
filesaveaswebp|advancedcommand|菜单命令/文件/另存为|另存为 WebP|另存为 WebP,filesaveaswebp,file,save
28691CF0-C95B-4afc-A4C2-75E46D4F689D|advancedcommand|菜单命令/文件/另存为|另存为 PSB（格式推断）|另存为 PSB（格式推断）,Save as PSB,Photoshop 大文档,28691CF0-C95B-4afc-A4C2-75E46D4F689D,28691CF0
3D617F46-7D99-44b2-80C1-2BEF6F9EBE33|advancedcommand|菜单命令/文件/另存为|另存为 PSD（格式推断）|另存为 PSD（格式推断）,Save as PSD,Photoshop 文档,3D617F46-7D99-44b2-80C1-2BEF6F9EBE33,3D617F46
filerevert|advancedcommand|菜单命令/文件/打开与保存|恢复|恢复,还原文件,重新载入,filerevert,file
filesavemergeimagebmp|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 BMP|导出为 BMP,filesavemergeimagebmp,file,save
filesavemergeimagejpg|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 JPEG|导出为 JPEG,filesavemergeimagejpg,file,save
filesavemergeimagepng|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 PNG|导出为 PNG,filesavemergeimagepng,file,save
filesavemergeimagetif|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 TIFF|导出为 TIFF,filesavemergeimagetif,file,save
filesavemergeimagetga|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 Targa|导出为 Targa,filesavemergeimagetga,file,save
filesavemergeimagewebp|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 WebP|导出为 WebP,filesavemergeimagewebp,file,save
28691CF0-C95B-4afc-A4C2-75E46D4F689D-2FB51A87-53F9-44D0-92A0-B0E0B2AE3AD7|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 PSB（格式推断）|导出为 PSB（格式推断）,Export Single Layer PSB,28691CF0-C95B-4afc-A4C2-75E46D4F689D-2FB51A87-53F9-44D0-92A0-B0E0B2AE3AD7,28691CF0
3D617F46-7D99-44b2-80C1-2BEF6F9EBE33-2FB51A87-53F9-44D0-92A0-B0E0B2AE3AD7|advancedcommand|菜单命令/文件/拼合图像后导出|导出为 PSD（格式推断）|导出为 PSD（格式推断）,Export Single Layer PSD,3D617F46-7D99-44b2-80C1-2BEF6F9EBE33-2FB51A87-53F9-44D0-92A0-B0E0B2AE3AD7,3D617F46
8B1A4AF1-CDE3-45A9-81BB-6E59F09D2E44-2FB51A87-53F9-44D0-92A0-B0E0B2AE3AD7|advancedcommand|菜单命令/文件/拼合图像后导出|拼合导出格式命令（ID前缀 8B1A4AF1）|拼合导出格式命令（ID前缀 8B1A4AF1）,Export Single Layer unknown format,8B1A4AF1-CDE3-45A9-81BB-6E59F09D2E44-2FB51A87-53F9-44D0-92A0-B0E0B2AE3AD7,8B1A4AF1
pageexport|advancedcommand|菜单命令/文件/导出/批量导出|批量导出|批量导出,批量导出页面,pageexport,page,export,导出多页,导出多个页面,导出批量导出
pagebookbinding3dpreview|advancedcommand|菜单命令/文件/导出/装订与出版|装订 3D 预览|装订 3D 预览,pagebookbinding3dpreview,page,view,同人志3D预览,导出装订预览
pagebookbindingexport|advancedcommand|菜单命令/文件/导出/装订与出版|输出同人志打印数据|输出同人志打印数据,pagebookbindingexport,page,export,导出同人志,导出打印数据,导出输出同人志打印数据
pagebookbindingopenexportdata|advancedcommand|菜单命令/文件/导出/装订与出版|打开同人志打印数据输出位置|打开同人志打印数据输出位置,pagebookbindingopenexportdata,open,page,export,打开同人志输出位置
pagebookbindingepubexport|advancedcommand|菜单命令/文件/导出/装订与出版|输出 EPUB 电子书|输出 EPUB 电子书,pagebookbindingepubexport,page,export,导出EPUB,导出EPUB电子书,导出输出 EPUB 电子书
pagebookbindingopenepubexportdata|advancedcommand|菜单命令/文件/导出/装订与出版|打开 EPUB 文件的输出位置|打开 EPUB 文件的输出位置,pagebookbindingopenepubexportdata,open,page,export,打开EPUB输出位置
pagebookbindingepubsettings|advancedcommand|菜单命令/文件/导出/装订与出版|EPUB 电子书输出设置|EPUB 电子书输出设置,pagebookbindingepubsettings,page,EPUB输出设置,导出EPUB设置
exportimageseries|advancedcommand|菜单命令/文件/导出动画|连续图像|序列图像,exportimageseries,export,导出序列图像,导出序列,导出帧序列,导出图像序列,連續圖像,连续图像,导出连续图像,檔案/匯出動畫,文件/导出动画,导出动画
exportanimationgif|advancedcommand|菜单命令/文件/导出动画|动画GIF|GIF 动画,exportanimationgif,animation,export,导出GIF,导出GIF动画,导出动画GIF,导出动图,导出GIF 动画,動畫GIF,动画GIF,GIF动画,檔案/匯出動畫,文件/导出动画,导出动画
exportapng|advancedcommand|菜单命令/文件/导出动画|动画贴图(APNG)|动画贴图（APNG）,exportapng,export,导出APNG,导出动画贴图,导出APNG动画,导出动态图,导出动画贴图（APNG）,動畫貼圖(APNG),动画贴图(APNG),檔案/匯出動畫,文件/导出动画,导出动画
exportanimationwebp|advancedcommand|菜单命令/文件/导出动画|动画WebP|动画 WebP,exportanimationwebp,animation,export,导出WebP,导出动画WebP,导出动画 WebP,動畫WebP,动画WebP,檔案/匯出動畫,文件/导出动画,导出动画
exportmovie|advancedcommand|菜单命令/文件/导出动画|影片|影片,exportmovie,export,导出影片,导出视频,檔案/匯出動畫,文件/导出动画,导出动画
exportanimationcels|advancedcommand|菜单命令/文件/导出动画|输出动画胶片|导出动画胶片,exportanimationcels,animation,export,輸出動畫膠片,输出动画胶片,檔案/匯出動畫,文件/导出动画,导出动画
exporttimesheet|advancedcommand|菜单命令/文件/导出动画|时间表资讯|导出律表,exporttimesheet,export,导出曝光表,导出摄影表,時間表資訊,时间表资讯,时间表信息,檔案/匯出動畫,文件/导出动画,导出动画
exportforopentoonz|advancedcommand|菜单命令/文件/导出动画|OpenToonz场景档|OpenToonz 场景文件,exportforopentoonz,open,export,导出OpenToonz,导出场景文件,导出OpenToonz 场景文件,OpenToonz場景檔,OpenToonz场景文件,OpenToonz场景档,檔案/匯出動畫,文件/导出动画,导出动画
exportaudio|advancedcommand|菜单命令/文件/导出动画|音频|音频,exportaudio,export,导出音频,音訊,檔案/匯出動畫,文件/导出动画,导出动画
exportwebtoon|advancedcommand|菜单命令/文件/其他导出|导出条漫|导出条漫,exportwebtoon,export
exportvector|advancedcommand|菜单命令/文件/其他导出|导出矢量|导出矢量,exportvector,export
exportlayercomp|advancedcommand|菜单命令/文件/其他导出|图层复合导出|图层复合导出,exportlayercomp,layer,export,导出图层复合,导出图层复合导出
filetimelapserecordingenabled|advancedcommand|菜单命令/文件/缩时摄影|记录缩时摄影|记录缩时摄影,启用缩时摄影记录,filetimelapserecordingenabled,file,开始记录缩时摄影
filetimelapseexport|advancedcommand|菜单命令/文件/缩时摄影|导出缩时摄影|导出缩时摄影,filetimelapseexport,file,export
fileimportimage|advancedcommand|菜单命令/文件/导入|导入图像|导入图像,fileimportimage,file,import,导入图片
fileimportpattern|advancedcommand|菜单命令/文件/导入|从图像创建图案|从图像创建图案,fileimportpattern,file,import,导入图案,从图片创建图案
linkobjectimportexternal|advancedcommand|菜单命令/文件/导入|创建文件对象|创建文件对象,linkobjectimportexternal,import
animationimportmovie|advancedcommand|菜单命令/文件/导入|导入影片|导入影片,animationimportmovie,animation,import,导入动画影片,导入视频
fileimportmodel|advancedcommand|菜单命令/文件/导入|导入 3D 数据|导入 3D 数据,fileimportmodel,file,import,导入3D
fileimportvector|advancedcommand|菜单命令/文件/导入|导入矢量|导入矢量,fileimportvector,file,import
fileimportaudio|advancedcommand|菜单命令/文件/导入|导入音频|导入音频,fileimportaudio,file,import,导入声音
pagemultiimport|advancedcommand|菜单命令/文件/导入/扫描|批量导入|批量导入,pagemultiimport,page,import
fileestimatebodyposefromfile|advancedcommand|菜单命令/文件/导入/扫描|姿势扫描器（图像，先行预览）|姿势扫描器（图像，先行预览）,fileestimatebodyposefromfile,file,姿势扫描器
fileimport3dposefromposemaniacs|advancedcommand|菜单命令/文件/导入|3D 姿势（POSEMANIACS）|3D 姿势（POSEMANIACS）,fileimport3dposefromposemaniacs,file,import
filescanimage|advancedcommand|菜单命令/文件/导入/扫描|扫描|扫描,filescanimage,file
pageautoscanimage|advancedcommand|菜单命令/文件/导入/扫描|连续扫描|连续扫描,pageautoscanimage,page
fileselectscanner|advancedcommand|菜单命令/文件/导入/扫描|选择扫描设备|选择扫描设备,fileselectscanner,file,select
importtimesheet|advancedcommand|菜单命令/文件/导入|导入律表|导入律表,importtimesheet,import
pagebatch|advancedcommand|菜单命令/文件/批量处理|批量处理|批量处理,pagebatch,page
fileprintsetting|advancedcommand|菜单命令/文件/打印|打印设置|打印设置,fileprintsetting,file,print
fileprint|advancedcommand|菜单命令/文件/打印|打印|打印,印刷,打印文件,fileprint,file,print
applicationpreference|advancedcommand|菜单命令/应用|环境设置|环境设置,applicationpreference
applicationprivacysetting|advancedcommand|菜单命令/应用|隐私设置|隐私设置,applicationprivacysetting
applicationshortcutsetting|advancedcommand|菜单命令/应用|快捷键设置|快捷键设置,applicationshortcutsetting,cut
applicationmodifykeysetting|advancedcommand|菜单命令/应用|修饰键设置|修饰键设置,applicationmodifykeysetting
applicationtoolbarsetting|advancedcommand|菜单命令/应用|命令栏设置|命令栏设置,applicationtoolbarsetting,tool
applicationfontmanagement|advancedcommand|菜单命令/应用|字体管理|字体管理,applicationfontmanagement
applicationremotecontrollerconnection|advancedcommand|菜单命令/应用|Tab-Mate 控制器设置|Tab-Mate 控制器设置,applicationremotecontrollerconnection
applicationjoypadsetting|advancedcommand|菜单命令/应用|游戏手柄设置|游戏手柄设置,applicationjoypadsetting
applicationradialmenusetting|advancedcommand|菜单命令/应用|快捷菜单设置|快捷菜单设置,applicationradialmenusetting
applicationwirelesstabmatesetting|advancedcommand|菜单命令/应用|CLIP STUDIO TABMATE 设置|CLIP STUDIO TABMATE 设置,applicationwirelesstabmatesetting
applicationtoolrotationsetting|advancedcommand|菜单命令/应用|工具旋转设置|工具旋转设置,applicationtoolrotationsetting,tool
applicationtabmatebleconnection|advancedcommand|菜单命令/应用|TABMATE 蓝牙连接|TABMATE 蓝牙连接,applicationtabmatebleconnection
applicationbrushtracking|advancedcommand|菜单命令/应用|笔刷追踪|笔刷追踪,applicationbrushtracking,brush
filebootclipstudio|advancedcommand|菜单命令/应用|打开 CLIP STUDIO|打开 CLIP STUDIO,filebootclipstudio,file
applicationquit|advancedcommand|菜单命令/应用/退出|退出 CLIP STUDIO PAINT|退出 CLIP STUDIO PAINT,结束程序,关闭程序,applicationquit
undo|basiccommand|菜单命令/编辑/基础|撤销|撤销,undo
redo|basiccommand|菜单命令/编辑/基础|重做|重做,redo
cut|basiccommand|菜单命令/编辑/基础|剪切|剪切,cut
copy|basiccommand|菜单命令/编辑/基础|复制|复制,copy
editcopyvectorassvg|advancedcommand|菜单命令/编辑/基础|以 SVG 格式复制矢量|以 SVG 格式复制矢量,editcopyvectorassvg,edit,copy
paste|basiccommand|菜单命令/编辑/基础|粘贴|粘贴,贴上,paste
editpasteatshownposition|advancedcommand|菜单命令/编辑/基础|粘贴到显示位置|粘贴到显示位置,原位粘贴,editpasteatshownposition,edit,paste
clear|basiccommand|菜单命令/编辑/基础|删除|删除,清除选区内容,清除,clear
editclearoutofselectarea|advancedcommand|菜单命令/编辑/基础|删除选区外|删除选区外,editclearoutofselectarea,select,edit
editsuperresolution|advancedcommand|菜单命令/编辑/图像修饰|智能平滑|智能平滑,editsuperresolution,edit
edittoneremovalremove|advancedcommand|菜单命令/编辑/图像修饰|清除网点|清除网点,edittoneremovalremove,edit
edittoneremovalgrayscale|advancedcommand|菜单命令/编辑/图像修饰|将网点转换为灰度|将网点转换为灰度,edittoneremovalgrayscale,edit
editpaint|advancedcommand|菜单命令/编辑/填充与上色|填充|填充,填充前景色,editpaint,edit
editdetailpaint|advancedcommand|菜单命令/编辑/填充与上色|高级填充|高级填充,editdetailpaint,edit
editautopaintwithouthint|advancedcommand|菜单命令/编辑/填充与上色|全自动上色|全自动上色,editautopaintwithouthint,edit
editautopaintwithhint|advancedcommand|菜单命令/编辑/填充与上色|使用提示图像上色|使用提示图像上色,editautopaintwithhint,edit
editautopaintdetail|advancedcommand|菜单命令/编辑/填充与上色|使用高级设置|使用高级设置,editautopaintdetail,edit
editfakeshading|advancedcommand|菜单命令/编辑/图像修饰|自动阴影|自动阴影,editfakeshading,edit
editchangelinecolor|advancedcommand|菜单命令/编辑/图像修饰|将线条颜色改为绘图色|将线条颜色改为绘图色,editchangelinecolor,color,edit
editbordering|advancedcommand|菜单命令/编辑/图像修饰|描边|描边,editbordering,edit
editbrightnesstoalpha|advancedcommand|菜单命令/编辑/图像修饰|将亮度转换为不透明度|将亮度转换为不透明度,editbrightnesstoalpha,edit
editregistlayermaterial|advancedcommand|菜单命令/编辑/注册素材|注册为图像素材|注册为图像素材,editregistlayermaterial,layer,edit
editregistlayertemplate|advancedcommand|菜单命令/编辑/注册素材|注册为模板素材|注册为模板素材,editregistlayertemplate,layer,edit
editregistanimationmaterial|advancedcommand|菜单命令/编辑/注册素材|注册为动画素材|注册为动画素材,editregistanimationmaterial,animation,edit
filterbrightnessandcontrast|advancedcommand|菜单命令/编辑/色调调整|亮度/对比度|亮度/对比度,filterbrightnessandcontrast,filter
filterhsv|advancedcommand|菜单命令/编辑/色调调整|色相/饱和度/明度|色相/饱和度/明度,filterhsv,filter
filterposterize|advancedcommand|菜单命令/编辑/色调调整|色调分离|色调分离,filterposterize,filter
filterinvert|advancedcommand|菜单命令/编辑/色调调整|反相|反相,filterinvert,filter
filterlevel|advancedcommand|菜单命令/编辑/色调调整|色阶|色阶,filterlevel,filter
filtertonecurve|advancedcommand|菜单命令/编辑/色调调整|曲线|曲线,filtertonecurve,filter
filtercolorbalance|advancedcommand|菜单命令/编辑/色调调整|色彩平衡|色彩平衡,filtercolorbalance,filter,color
filterbinarization|advancedcommand|菜单命令/编辑/色调调整|二值化|二值化,filterbinarization,filter
filtergradientmap|advancedcommand|菜单命令/编辑/色调调整|渐变映射|渐变映射,filtergradientmap,filter
filtercolortransfer|advancedcommand|菜单命令/编辑/色调调整|颜色参考|颜色参考,filtercolortransfer,filter,color
transformstretch|advancedcommand|菜单命令/编辑/变换/缩放与旋转|缩放/旋转|缩放/旋转,放大・缩小・旋转,变形,transformstretch
transformstretchonly|advancedcommand|菜单命令/编辑/变换/缩放与旋转|仅缩放|仅缩放,缩放,transformstretchonly
transformrotateonly|advancedcommand|菜单命令/编辑/变换/缩放与旋转|仅旋转|仅旋转,旋转,transformrotateonly,rotate
transformfree|advancedcommand|菜单命令/编辑/变换|自由变换|自由变换,自由变形,transformfree
transformtrapezoid|advancedcommand|菜单命令/编辑/变换|歪曲|歪曲,扭曲,变形,transformtrapezoid
transformparallelogram|advancedcommand|菜单命令/编辑/变换|平行歪曲|平行歪曲,倾斜,transformparallelogram
transformisopodtrapezoid|advancedcommand|菜单命令/编辑/变换|透视歪曲|透视歪曲,透视,transformisopodtrapezoid
transformreversehorz|advancedcommand|菜单命令/编辑/变换|水平翻转|水平翻转,transformreversehorz
transformreversevert|advancedcommand|菜单命令/编辑/变换|垂直翻转|垂直翻转,transformreversevert
transformmesh|advancedcommand|菜单命令/编辑/变换|网格变形|网格变形,transformmesh
transformpuppet|advancedcommand|菜单命令/编辑/变换|人偶变换|人偶变换,transformpuppet
transformfix|advancedcommand|菜单命令/编辑/变换/确认|确定|确定,确认变换,应用,transformfix
transformcancel|advancedcommand|菜单命令/编辑/变换/确认|取消|取消,取消变换,transformcancel
editaligntop|advancedcommand|菜单命令/编辑/对齐与分布|对齐上边缘|对齐上边缘,editaligntop,edit
editalignverticalcenter|advancedcommand|菜单命令/编辑/对齐与分布|垂直方向中心对齐|垂直方向中心对齐,editalignverticalcenter,edit
editalignbottom|advancedcommand|菜单命令/编辑/对齐与分布|对齐下边缘|对齐下边缘,editalignbottom,edit
editalignleft|advancedcommand|菜单命令/编辑/对齐与分布|对齐左边缘|对齐左边缘,editalignleft,edit
editalignhorizontalcenter|advancedcommand|菜单命令/编辑/对齐与分布|水平方向中心对齐|水平方向中心对齐,editalignhorizontalcenter,edit
editalignright|advancedcommand|菜单命令/编辑/对齐与分布|对齐右边缘|对齐右边缘,editalignright,edit
editdistributetop|advancedcommand|菜单命令/编辑/对齐与分布|分布上边缘|分布上边缘,editdistributetop,edit
editdistributeverticalcenter|advancedcommand|菜单命令/编辑/对齐与分布|垂直方向中心分布|垂直方向中心分布,editdistributeverticalcenter,edit
editdistributebottom|advancedcommand|菜单命令/编辑/对齐与分布|分布下边缘|分布下边缘,editdistributebottom,edit
editdistributeleft|advancedcommand|菜单命令/编辑/对齐与分布|分布左边缘|分布左边缘,editdistributeleft,edit
editdistributehorizontalcenter|advancedcommand|菜单命令/编辑/对齐与分布|水平方向中心分布|水平方向中心分布,editdistributehorizontalcenter,edit
editdistributeright|advancedcommand|菜单命令/编辑/对齐与分布|分布右边缘|分布右边缘,editdistributeright,edit
editspacingdistributevertical|advancedcommand|菜单命令/编辑/对齐与分布|垂直方向均匀分布|垂直方向均匀分布,editspacingdistributevertical,edit
editspacingdistributehorizontal|advancedcommand|菜单命令/编辑/对齐与分布|水平方向均匀分布|水平方向均匀分布,editspacingdistributehorizontal,edit
editalignbasearealayer|advancedcommand|菜单命令/编辑/对齐与分布/基准|以对齐对象为基准|以对齐对象为基准,editalignbasearealayer,layer,edit
editalignbaseareacanvas|advancedcommand|菜单命令/编辑/对齐与分布/基准|以画布为基准|以画布为基准,editalignbaseareacanvas,canvas,edit
editalignbaseareaselectarea|advancedcommand|菜单命令/编辑/对齐与分布/基准|以选区为基准|以选区为基准,editalignbaseareaselectarea,select,edit
editalignbaseareaguide|advancedcommand|菜单命令/编辑/对齐与分布/基准|以参考线为基准|以参考线为基准,editalignbaseareaguide,edit
editalignbaseareaauto|advancedcommand|菜单命令/编辑/对齐与分布/基准|自动决定基准|自动决定基准,editalignbaseareaauto,edit
editalignusedrawrect|advancedcommand|菜单命令/编辑/对齐与分布|对齐文本的绘制边界|对齐文本的绘制边界,editalignusedrawrect,edit
editalignusevectorcoreline|advancedcommand|菜单命令/编辑/对齐与分布|对齐矢量中心线|对齐矢量中心线,editalignusevectorcoreline,edit
editquickshapeenabled|advancedcommand|菜单命令/编辑/智能图形|启用智能图形|启用智能图形,editquickshapeenabled,edit
editquickshapeexecute|advancedcommand|菜单命令/编辑/智能图形|绘制结束时长按以修正形状|绘制结束时长按以修正形状,editquickshapeexecute,edit,cut
editquickshapeedit|advancedcommand|菜单命令/编辑/智能图形|编辑图形|编辑图形,editquickshapeedit,edit
editquickshapeexecutestraightline|advancedcommand|菜单命令/编辑/智能图形|修正为直线|修正为直线,editquickshapeexecutestraightline,edit,cut
editquickshapeexecutecurve|advancedcommand|菜单命令/编辑/智能图形|修正为曲线|修正为曲线,editquickshapeexecutecurve,edit,cut
editquickshapeexecutecontinuouscurve|advancedcommand|菜单命令/编辑/智能图形|修正为连续曲线|修正为连续曲线,editquickshapeexecutecontinuouscurve,edit,cut
editquickshapeexecutepolyline|advancedcommand|菜单命令/编辑/智能图形|修正为折线|修正为折线,editquickshapeexecutepolyline,edit,cut
editquickshapeexecuteoval|advancedcommand|菜单命令/编辑/智能图形|修正为椭圆|修正为椭圆,editquickshapeexecuteoval,edit,cut
editquickshapeexecutecircle|advancedcommand|菜单命令/编辑/智能图形|修正为正圆|修正为正圆,editquickshapeexecutecircle,edit,cut
editquickshapeexecutetriangle|advancedcommand|菜单命令/编辑/智能图形|修正为三角形|修正为三角形,editquickshapeexecutetriangle,edit,cut
editquickshapeexecuteequilateraltriangle|advancedcommand|菜单命令/编辑/智能图形|修正为正三角形|修正为正三角形,editquickshapeexecuteequilateraltriangle,edit,cut
editquickshapeexecutequadrilateral|advancedcommand|菜单命令/编辑/智能图形|修正为四边形|修正为四边形,editquickshapeexecutequadrilateral,edit,cut
editquickshapeexecuterectangle|advancedcommand|菜单命令/编辑/智能图形|修正为矩形|修正为矩形,editquickshapeexecuterectangle,edit,cut
editquickshapeexecutesquare|advancedcommand|菜单命令/编辑/智能图形|修正为正方形|修正为正方形,editquickshapeexecutesquare,edit,cut
editquickshapeexecutepolygon|advancedcommand|菜单命令/编辑/智能图形|修正为多边形|修正为多边形,editquickshapeexecutepolygon,edit,cut
editquickshapeexecuteregularpolygon|advancedcommand|菜单命令/编辑/智能图形|修正为正多边形|修正为正多边形,editquickshapeexecuteregularpolygon,edit,cut
pagechangeresolution|advancedcommand|菜单命令/编辑/画布尺寸|改变图像分辨率|改变图像分辨率,图像大小,pagechangeresolution,page
pagechangecanvassize|advancedcommand|菜单命令/编辑/画布尺寸|改变画布大小|改变画布大小,画布大小,pagechangecanvassize,page,canvas
editshiftdrawingasinsertion|advancedcommand|菜单命令/编辑/画布尺寸|插入区域|插入区域,editshiftdrawingasinsertion,edit
editshiftdrawingasdeletion|advancedcommand|菜单命令/编辑/画布尺寸|删除区域|删除区域,editshiftdrawingasdeletion,edit
pagechangecanvassizetoselectarea|advancedcommand|菜单命令/编辑/画布尺寸|裁剪到选区|裁剪到选区,裁剪,pagechangecanvassizetoselectarea,page,select,canvas
pagerotatecanvasclockwise90|advancedcommand|菜单命令/编辑/画布旋转与翻转|顺时针旋转画布 90 度|顺时针旋转画布 90 度,pagerotatecanvasclockwise90,page,canvas,rotate,lock
pagerotatecanvas180|advancedcommand|菜单命令/编辑/画布旋转与翻转|旋转画布 180 度|旋转画布 180 度,pagerotatecanvas180,page,canvas,rotate
pagerotatecanvascounterclockwise90|advancedcommand|菜单命令/编辑/画布旋转与翻转|逆时针旋转画布 90 度|逆时针旋转画布 90 度,pagerotatecanvascounterclockwise90,page,canvas,rotate,lock
pagereversecanvashorizontal|advancedcommand|菜单命令/编辑/画布旋转与翻转|水平翻转画布|水平翻转画布,pagereversecanvashorizontal,page,canvas
pagereversecanvasvertical|advancedcommand|菜单命令/编辑/画布旋转与翻转|垂直翻转画布|垂直翻转画布,pagereversecanvasvertical,page,canvas
editcanvassetting|advancedcommand|菜单命令/编辑/画布设置|画布属性|画布属性,editcanvassetting,canvas,edit
editclearhistory|advancedcommand|菜单命令/编辑/清除历史|清除历史记录|清除历史记录,editclearhistory,edit,history
editclearworktime|advancedcommand|菜单命令/编辑/清除历史|清除画布工作时间|清除画布工作时间,editclearworktime,edit
applicationscreeneyecolorpicker|advancedcommand|菜单命令/编辑/屏幕拾色|屏幕拾色|屏幕拾色,屏幕取色,从画面取色,applicationscreeneyecolorpicker,color
applicationscreeneyecolorpickerwithminimize|advancedcommand|菜单命令/编辑/屏幕拾色|屏幕拾色（隐藏窗口）|屏幕拾色（隐藏窗口）,隐藏窗口取色,applicationscreeneyecolorpickerwithminimize,color
pageopenselected|advancedcommand|菜单命令/页面/页面管理|打开页面|打开页面,pageopenselected,open,page,select
pageopennewtab|advancedcommand|菜单命令/页面/页面管理|在新选项卡中打开页面|在新选项卡中打开页面,pageopennewtab,new,open,page
pagefirst|advancedcommand|菜单命令/页面/页面管理|第一页|第一页,pagefirst,page
pageprevious|advancedcommand|菜单命令/页面/页面管理|上一页|上一页,pageprevious,page
pagenext|advancedcommand|菜单命令/页面/页面管理|下一页|下一页,pagenext,page
pagelast|advancedcommand|菜单命令/页面/页面管理|最后一页|最后一页,pagelast,page
pagejump|advancedcommand|菜单命令/页面/页面管理|指定页面|指定页面,pagejump,page
pagenew|advancedcommand|菜单命令/页面/页面管理|添加页面|添加页面,pagenew,new,page
pagenewdetail|advancedcommand|菜单命令/页面/页面管理|添加页面（高级选项）|添加页面（高级选项）,pagenewdetail,new,page
pageimport|advancedcommand|菜单命令/页面/页面管理|导入页面|导入页面,pageimport,page,import
pagereplace|advancedcommand|菜单命令/页面/页面管理|替换页面|替换页面,pagereplace,page
pagecopy|advancedcommand|菜单命令/页面/页面管理|复制页面|复制页面,pagecopy,page,copy
pagedelete|advancedcommand|菜单命令/页面/页面管理|删除页面|删除页面,pagedelete,page,delete
pagecombine|advancedcommand|菜单命令/页面/页面管理|拼接成跨页|拼接成跨页,pagecombine,page
pagesplit|advancedcommand|菜单命令/页面/页面管理|拆分成单页|拆分成单页,pagesplit,page
pagechangepagesetting|advancedcommand|菜单命令/页面/页面管理|变更页面基本设置|变更页面基本设置,pagechangepagesetting,page
pagechangeprojectsetting|advancedcommand|菜单命令/页面/页面管理|变更作品基本设置|变更作品基本设置,pagechangeprojectsetting,page
pagerearrange|advancedcommand|菜单命令/页面/页面管理|页面文件名称排序|页面文件名称排序,pagerearrange,page
pageopengallerywindow|advancedcommand|菜单命令/页面/页面管理|打开页面管理窗口|打开页面管理窗口,pageopengallerywindow,open,page,window
pagegallerywindowlayouttab|advancedcommand|菜单命令/页面/页面管理窗口|选项卡布局|选项卡布局,pagegallerywindowlayouttab,page,window
pagegallerywindowlayoutleft|advancedcommand|菜单命令/页面/页面管理窗口|左侧布局|左侧布局,pagegallerywindowlayoutleft,page,window
pagegallerywindowlayoutright|advancedcommand|菜单命令/页面/页面管理窗口|右侧布局|右侧布局,pagegallerywindowlayoutright,page,window
pagegallerywindowlayoutupper|advancedcommand|菜单命令/页面/页面管理窗口|上方布局|上方布局,pagegallerywindowlayoutupper,page,window
pagegallerywindowlayoutlower|advancedcommand|菜单命令/页面/页面管理窗口|下方布局|下方布局,pagegallerywindowlayoutlower,page,window
pagegallerywindowautoscroll|advancedcommand|菜单命令/页面/页面管理窗口|自动滚动|自动滚动,pagegallerywindowautoscroll,page,window
pagegallerywindowpagereordertypedrag|advancedcommand|菜单命令/页面/页面管理窗口|拖动排序|拖动排序,pagegallerywindowpagereordertypedrag,page,window
pagegallerywindowpagereordertypectrldrag|advancedcommand|菜单命令/页面/页面管理窗口|Ctrl+拖动排序|Ctrl+拖动排序,pagegallerywindowpagereordertypectrldrag,page,window
pagegallerywindowshowstylebook|advancedcommand|菜单命令/页面/页面管理窗口|适合装订作品|适合装订作品,pagegallerywindowshowstylebook,page,window
pagegallerywindowshowstylewebtoon|advancedcommand|菜单命令/页面/页面管理窗口|适合条漫作品|适合条漫作品,pagegallerywindowshowstylewebtoon,page,window
pagegallerywindowwebtoonwrapdirectionleft|advancedcommand|菜单命令/页面/页面管理窗口|条漫折回方向：左侧|条漫折回方向：左侧,pagegallerywindowwebtoonwrapdirectionleft,page,window
pagegallerywindowwebtoonwrapdirectionright|advancedcommand|菜单命令/页面/页面管理窗口|条漫折回方向：右侧|条漫折回方向：右侧,pagegallerywindowwebtoonwrapdirectionright,page,window
pageapplylayercomp|advancedcommand|菜单命令/页面/页面管理|批量应用图层复合|批量应用图层复合,pageapplylayercomp,page,layer,apply
pagebookbindingmode|advancedcommand|菜单命令/页面/装订|显示装订列表|显示装订列表,装订处理,pagebookbindingmode,page
pagebookbindingprefix|advancedcommand|菜单命令/页面/装订|交稿文件名设置|交稿文件名设置,pagebookbindingprefix,page
pagebookbindingcoverswap|advancedcommand|菜单命令/页面/装订|启用封面排序|启用封面排序,pagebookbindingcoverswap,page
pagestoryeditoropen|advancedcommand|菜单命令/页面/故事编辑器|打开故事编辑器|打开故事编辑器,pagestoryeditoropen,open,page,edit
pagestoryeditorinserttext|advancedcommand|菜单命令/页面/故事编辑器|新建文本|新建文本,pagestoryeditorinserttext,page,edit
pagestoryeditorremovetext|advancedcommand|菜单命令/页面/故事编辑器|删除文本|删除文本,pagestoryeditorremovetext,page,edit
pagestoryeditorapplyproperty|advancedcommand|菜单命令/页面/故事编辑器|对文本应用工具属性|对文本应用工具属性,pagestoryeditorapplyproperty,page,edit,apply
pagestoryeditorsearch|advancedcommand|菜单命令/页面/故事编辑器|查找和替换|查找和替换,pagestoryeditorsearch,page,edit
pagecollaborationrefresh|advancedcommand|菜单命令/页面/协作|更新工作文件夹|更新工作文件夹,pagecollaborationrefresh,page
pagecollaborationcommit|advancedcommand|菜单命令/页面/协作|将修改提交到协作数据|将修改提交到协作数据,pagecollaborationcommit,page
pagecollaborationshowlog|advancedcommand|菜单命令/页面/协作|显示日志|显示日志,pagecollaborationshowlog,page
pagecollaborationbeginedit|advancedcommand|菜单命令/页面/协作|设置工作负责人|设置工作负责人,pagecollaborationbeginedit,page,edit
pagecollaborationendedit|advancedcommand|菜单命令/页面/协作|解除工作负责人设置|解除工作负责人设置,pagecollaborationendedit,page,edit
pagecollaborationshowedit|advancedcommand|菜单命令/页面/协作|显示成员批注|显示成员批注,pagecollaborationshowedit,page,edit
pagecollaborationcancel|advancedcommand|菜单命令/页面/协作|还原工作文件夹的变更|还原工作文件夹的变更,pagecollaborationcancel,page
pagecollaborationopenconflicted|advancedcommand|菜单命令/页面/协作|打开冲突文件|打开冲突文件,pagecollaborationopenconflicted,open,page
pagecollaborationremoveconflicted|advancedcommand|菜单命令/页面/协作|解决冲突|解决冲突,pagecollaborationremoveconflicted,page
pagecollaborationstart|advancedcommand|菜单命令/页面/协作|准备协作数据|准备协作数据,pagecollaborationstart,page
pagecollaborationobtain|advancedcommand|菜单命令/页面/协作|获取协作数据|获取协作数据,pagecollaborationobtain,page
pagecollaborationshowsetting|advancedcommand|菜单命令/页面/协作|显示协作设置|显示协作设置,pagecollaborationshowsetting,page
animationnewanimationfolder|advancedcommand|菜单命令/动画/新建|新建动画文件夹|新建动画文件夹,animationnewanimationfolder,new,animation,folder
animationnew2dcamerafolder|advancedcommand|菜单命令/动画/新建|新建 2D 摄像机文件夹|新建 2D 摄像机文件夹,animationnew2dcamerafolder,new,animation,folder
animationnewaudiolayer|advancedcommand|菜单命令/动画/新建|新建音频图层|新建音频图层,animationnewaudiolayer,new,animation,layer
animationcelnew|advancedcommand|菜单命令/动画/新建|新建动画胶片|新建动画胶片,animationcelnew,new,animation
animationdeletecelindex|advancedcommand|菜单命令/动画/轨道编辑|删除轨道|删除轨道,animationdeletecelindex,animation,delete
animationcutcelindex|advancedcommand|菜单命令/动画/轨道编辑|剪切轨道|剪切轨道,animationcutcelindex,animation,cut
animationcopycelindex|advancedcommand|菜单命令/动画/轨道编辑|复制轨道|复制轨道,animationcopycelindex,animation,copy
animationpastecelindex|advancedcommand|菜单命令/动画/轨道编辑|粘贴轨道|粘贴轨道,animationpastecelindex,animation,paste
animationenablelayerkeyframe|advancedcommand|菜单命令/动画/关键帧|启用图层关键帧|启用图层关键帧,animationenablelayerkeyframe,animation,layer
animationaddkeyframe|advancedcommand|菜单命令/动画/关键帧|添加关键帧|添加关键帧,animationaddkeyframe,animation
animationconstantinterpolation|advancedcommand|菜单命令/动画/关键帧|将关键帧变更为固定值插值|将关键帧变更为固定值插值,animationconstantinterpolation,animation
animationlinearinterpolation|advancedcommand|菜单命令/动画/关键帧|将关键帧变更为匀速插值|将关键帧变更为匀速插值,animationlinearinterpolation,animation
animationsmoothinterpolation|advancedcommand|菜单命令/动画/关键帧|将关键帧变更为平滑插值|将关键帧变更为平滑插值,animationsmoothinterpolation,animation
animationedittransformedlayer|advancedcommand|菜单命令/动画/关键帧|编辑启用关键帧的图层|编辑启用关键帧的图层,animationedittransformedlayer,animation,layer,edit
animationdeleteallkeyframe|advancedcommand|菜单命令/动画/关键帧|删除所有关键帧|删除所有关键帧,animationdeleteallkeyframe,animation,delete
animationcelassignment|advancedcommand|菜单命令/动画/胶片|指定胶片|指定胶片,animationcelassignment,animation
animationcelbatchassignment|advancedcommand|菜单命令/动画/胶片|批量指定胶片|批量指定胶片,animationcelbatchassignment,animation
animationcelassignmentnew|advancedcommand|菜单命令/动画/胶片|创建所有对应的胶片|创建所有对应的胶片,animationcelassignmentnew,new,animation
animationcelnormalizebytimelineorder|advancedcommand|菜单命令/动画/胶片|以时间轴顺序规范化|以时间轴顺序规范化,animationcelnormalizebytimelineorder,animation
animationcelnormalizebylayerorder|advancedcommand|菜单命令/动画/胶片|以图层顺序规范化|以图层顺序规范化,animationcelnormalizebylayerorder,animation,layer
animationselectpreviousanimationcel|advancedcommand|菜单命令/动画/胶片|选择上一胶片|选择上一胶片,animationselectpreviousanimationcel,animation,select
animationselectnextanimationcel|advancedcommand|菜单命令/动画/胶片|选择下一胶片|选择下一胶片,animationselectnextanimationcel,animation,select
animationcombinclip|advancedcommand|菜单命令/动画/片段与显示|合并片段|合并片段,animationcombinclip,animation
animationdivideclip|advancedcommand|菜单命令/动画/片段与显示|分割片段|分割片段,animationdivideclip,animation
animationvisiblethereafter|advancedcommand|菜单命令/动画/片段与显示|设为开始显示帧|设为开始显示帧,animationvisiblethereafter,animation
animationnotvisiblethereafter|advancedcommand|菜单命令/动画/片段与显示|设为结束显示帧|设为结束显示帧,animationnotvisiblethereafter,animation
animationfceditmode|advancedcommand|菜单命令/动画/函数曲线|函数曲线编辑模式|函数曲线编辑模式,animationfceditmode,animation,edit
animationfcgridlockx|advancedcommand|菜单命令/动画/函数曲线|吸附于 X 轴方向|吸附于 X 轴方向,animationfcgridlockx,animation,lock
animationfcgridlocky|advancedcommand|菜单命令/动画/函数曲线|吸附于 Y 轴方向|吸附于 Y 轴方向,animationfcgridlocky,animation,lock
animationfcbreakkeyswitch|advancedcommand|菜单命令/动画/函数曲线|分割关键帧前后的曲线|分割关键帧前后的曲线,animationfcbreakkeyswitch,animation
animationplaystop|advancedcommand|菜单命令/动画/播放|播放/停止|播放/停止,animationplaystop,animation
animationplaytypenormal|advancedcommand|菜单命令/动画/播放|实时播放|实时播放,animationplaytypenormal,animation
animationplaytypeallframe|advancedcommand|菜单命令/动画/播放|播放所有帧|播放所有帧,animationplaytypeallframe,animation
animationplaytypeloop|advancedcommand|菜单命令/动画/播放|循环播放|循环播放,animationplaytypeloop,animation
animationplayenable2dcamera|advancedcommand|菜单命令/动画/播放|渲染 2D 摄像机|渲染 2D 摄像机,animationplayenable2dcamera,animation
animationplayenableprecache|advancedcommand|菜单命令/动画/播放|在开始播放之前进行渲染|在开始播放之前进行渲染,animationplayenableprecache,animation
animationplayqualityspeed|advancedcommand|菜单命令/动画/播放|速度优先|速度优先,animationplayqualityspeed,animation
animationplayqualityimage|advancedcommand|菜单命令/动画/播放|品质优先|品质优先,animationplayqualityimage,animation
animationmovetostartframe|advancedcommand|菜单命令/动画/帧移动|转到开头帧|转到开头帧,animationmovetostartframe,animation
animationmovetoendframe|advancedcommand|菜单命令/动画/帧移动|转到结束帧|转到结束帧,animationmovetoendframe,animation
animationmovetopreviousframe|advancedcommand|菜单命令/动画/帧移动|上一帧|上一帧,animationmovetopreviousframe,animation
animationmovetonextframe|advancedcommand|菜单命令/动画/帧移动|下一帧|下一帧,animationmovetonextframe,animation
animationmovetopreviouskeyframe|advancedcommand|菜单命令/动画/帧移动|上一关键帧|上一关键帧,animationmovetopreviouskeyframe,animation
animationmovetonextkeyframe|advancedcommand|菜单命令/动画/帧移动|下一关键帧|下一关键帧,animationmovetonextkeyframe,animation
animationmovetospecifiedframe|advancedcommand|菜单命令/动画/帧移动|转到指定帧|转到指定帧,animationmovetospecifiedframe,animation
animationmovetotimelinelabel|advancedcommand|菜单命令/动画/帧移动|移动至时间轴标签|移动至时间轴标签,animationmovetotimelinelabel,animation
animationaddtimelinelabel|advancedcommand|菜单命令/动画/标签|新建时间轴标签|新建时间轴标签,animationaddtimelinelabel,animation
animationremovetimelinelabel|advancedcommand|菜单命令/动画/标签|删除时间轴标签|删除时间轴标签,animationremovetimelinelabel,animation
animationaddtracklabel|advancedcommand|菜单命令/动画/标签|新建轨道标签|新建轨道标签,animationaddtracklabel,animation
animationremovetracklabel|advancedcommand|菜单命令/动画/标签|删除轨道标签|删除轨道标签,animationremovetracklabel,animation
animationaddinbetweentracklabel|advancedcommand|菜单命令/动画/标签|创建中割轨道标签|创建中割轨道标签,animationaddinbetweentracklabel,animation
animationaddinvertinbetweentracklabel|advancedcommand|菜单命令/动画/标签|创建逆序表轨道标签|创建逆序表轨道标签,animationaddinvertinbetweentracklabel,animation
animationenabletimeline|advancedcommand|菜单命令/动画/时间轴|启用时间轴|启用时间轴,animationenabletimeline,animation
animationnewcut|advancedcommand|菜单命令/动画/时间轴|新建时间轴|新建时间轴,animationnewcut,new,animation,cut
animationprevioustimeline|advancedcommand|菜单命令/动画/时间轴|上一个时间轴|上一个时间轴,animationprevioustimeline,animation
animationnexttimeline|advancedcommand|菜单命令/动画/时间轴|下一个时间轴|下一个时间轴,animationnexttimeline,animation
animationchangesetting|advancedcommand|菜单命令/动画/时间轴|变更设置|变更设置,animationchangesetting,animation
animationchangeframerate|advancedcommand|菜单命令/动画/时间轴|变更帧速率|变更帧速率,animationchangeframerate,animation
animationeditcutorder|advancedcommand|菜单命令/动画/时间轴|时间轴管理|时间轴管理,animationeditcutorder,animation,edit,cut
animationinsertframe|advancedcommand|菜单命令/动画/时间轴|插入帧|插入帧,animationinsertframe,animation
animationremoveframe|advancedcommand|菜单命令/动画/时间轴|删除帧|删除帧,animationremoveframe,animation
animationexporttimesheet|advancedcommand|菜单命令/动画/律表|将律表信息应用于数字律表|将律表信息应用于数字律表,animationexporttimesheet,animation,export
animationimporttimesheet|advancedcommand|菜单命令/动画/律表|载入数字律表的编辑结果|载入数字律表的编辑结果,animationimporttimesheet,animation,import
animationexporttimesheetsettings|advancedcommand|菜单命令/动画/律表|数字律表设置|数字律表设置,animationexporttimesheetsettings,animation,export
animationenableexclusion|advancedcommand|菜单命令/动画/律表|东映动画数字律表路径设置|东映动画数字律表路径设置,animationenableexclusion,animation
animationenableonionskin|advancedcommand|菜单命令/动画/洋葱皮|启用洋葱皮|启用洋葱皮,animationenableonionskin,animation
animationonionskinsettings|advancedcommand|菜单命令/动画/洋葱皮|洋葱皮设置|洋葱皮设置,animationonionskinsettings,animation
animationswitchshowanimationcel|advancedcommand|菜单命令/动画/洋葱皮|仅显示正在编辑的胶片|仅显示正在编辑的胶片,animationswitchshowanimationcel,animation
animationswitchshowaroundcel|advancedcommand|菜单命令/动画/洋葱皮|以按键检查前后的胶片|以按键检查前后的胶片,animationswitchshowaroundcel,animation
layerlighttableenable|advancedcommand|菜单命令/动画/透写台|启用透写台|启用透写台,layerlighttableenable,layer,lighttable
layerlighttabletargetfix|advancedcommand|菜单命令/动画/透写台|将当前动画胶片固定为编辑对象|将当前动画胶片固定为编辑对象,layerlighttabletargetfix,layer,lighttable
layerregistreferfromselectlayer|advancedcommand|菜单命令/动画/透写台|注册所选图层|注册所选图层,layerregistreferfromselectlayer,layer,select
layerregistreferfromexternalfile|advancedcommand|菜单命令/动画/透写台|选择并注册文件|选择并注册文件,layerregistreferfromexternalfile,file,layer
layerregistreferfromclipboard|advancedcommand|菜单命令/动画/透写台|注册从其他画布复制的图层|注册从其他画布复制的图层,layerregistreferfromclipboard,layer
layerregistreferfromonionskin|advancedcommand|菜单命令/动画/透写台|注册洋葱皮图像|注册洋葱皮图像,layerregistreferfromonionskin,layer
layerremoveselectlighttablerefer|advancedcommand|菜单命令/动画/透写台|从透写台移除所选图像|从透写台移除所选图像,layerremoveselectlighttablerefer,layer,select,lighttable
layerremovealllighttablerefer|advancedcommand|菜单命令/动画/透写台|从透写台移除所有图像|从透写台移除所有图像,layerremovealllighttablerefer,layer,lighttable
layermovetargettorefercenter|advancedcommand|菜单命令/动画/透写台|将画布移动到中央|将画布移动到中央,layermovetargettorefercenter,layer
animationshow2dcamera|advancedcommand|菜单命令/动画/透写台|显示 2D 摄像机取景框|显示 2D 摄像机取景框,animationshow2dcamera,animation
animationshowlocus|advancedcommand|菜单命令/动画/透写台|显示摄像机轨迹|显示摄像机轨迹,animationshowlocus,animation
animationshowalllayerframe|advancedcommand|菜单命令/动画/透写台|显示所有图层的边框|显示所有图层的边框,animationshowalllayerframe,animation,layer
animationscrubbingaudio|advancedcommand|菜单命令/动画/透写台|移动帧时播放音频|移动帧时播放音频,animationscrubbingaudio,animation
layernew|advancedcommand|菜单命令/图层/新建|新建栅格图层|新建栅格图层,新建点阵图层,layernew,new,layer
layerrasternew|advancedcommand|菜单命令/图层/新建|栅格图层|栅格图层,layerrasternew,new,layer
layervectornew|advancedcommand|菜单命令/图层/新建|矢量图层|矢量图层,layervectornew,new,layer
layergradationfillnew|advancedcommand|菜单命令/图层/新建|渐变填充|渐变填充,layergradationfillnew,new,layer
layermonochromefillnew|advancedcommand|菜单命令/图层/新建|纯色填充|纯色填充,layermonochromefillnew,new,layer
layersimpletonenew|advancedcommand|菜单命令/图层/新建|网点|网点,layersimpletonenew,new,layer
layercomicframenew|advancedcommand|菜单命令/图层/新建|格子框组|格子框组,layercomicframenew,new,layer
layer3dnew|advancedcommand|菜单命令/图层/新建|3D 图层|3D 图层,layer3dnew,new,layer
layer3dnewwithdessindoll|advancedcommand|菜单命令/图层/新建|3D 素描人偶|3D 素描人偶,layer3dnewwithdessindoll,new,layer
layerpapernew|advancedcommand|菜单命令/图层/新建|新建纸张图层|新建纸张图层,layerpapernew,new,layer
layerfoilstampingnew|advancedcommand|菜单命令/图层/新建|光泽图层|光泽图层,layerfoilstampingnew,new,layer
layeradjustmentbrightnessandcontrastnew|advancedcommand|菜单命令/图层/新建调整图层|新建亮度/对比度调整图层|新建亮度/对比度调整图层,layeradjustmentbrightnessandcontrastnew,new,layer
layeradjustmenthsvnew|advancedcommand|菜单命令/图层/新建调整图层|新建色相/饱和度/明度调整图层|新建色相/饱和度/明度调整图层,layeradjustmenthsvnew,new,layer
layeradjustmentposterizenew|advancedcommand|菜单命令/图层/新建调整图层|新建色调分离调整图层|新建色调分离调整图层,layeradjustmentposterizenew,new,layer
layeradjustmentinvertnew|advancedcommand|菜单命令/图层/新建调整图层|新建反相调整图层|新建反相调整图层,layeradjustmentinvertnew,new,layer
layeradjustmentlevelnew|advancedcommand|菜单命令/图层/新建调整图层|新建色阶调整图层|新建色阶调整图层,layeradjustmentlevelnew,new,layer
layeradjustmenttonecurvenew|advancedcommand|菜单命令/图层/新建调整图层|新建曲线调整图层|新建曲线调整图层,layeradjustmenttonecurvenew,new,layer
layeradjustmentcolorbalancenew|advancedcommand|菜单命令/图层/新建调整图层|新建色彩平衡调整图层|新建色彩平衡调整图层,layeradjustmentcolorbalancenew,new,layer,color
layeradjustmentbinarizationnew|advancedcommand|菜单命令/图层/新建调整图层|新建二值化调整图层|新建二值化调整图层,layeradjustmentbinarizationnew,new,layer
layeradjustmentgradientmapnew|advancedcommand|菜单命令/图层/新建调整图层|新建渐变映射调整图层|新建渐变映射调整图层,layeradjustmentgradientmapnew,new,layer
layerfoldernew|advancedcommand|菜单命令/图层/新建|新建图层组|新建图层组,layerfoldernew,new,layer,folder
layerfoldernewandinsert|advancedcommand|菜单命令/图层/新建|新建图层组并插入|新建图层组并插入,layerfoldernewandinsert,new,layer,folder
layercancelfolder|advancedcommand|菜单命令/图层/新建|解除图层组|解除图层组,取消图层组,解除图层文件夹,layercancelfolder,layer,folder
layercopy|advancedcommand|菜单命令/图层/图层操作|复制图层|复制图层,layercopy,layer,copy
layerdelete|advancedcommand|菜单命令/图层/图层操作|删除图层|删除图层,layerdelete,layer,delete
layerdeleteallempty|advancedcommand|菜单命令/图层/图层操作|批量删除空图层|批量删除空图层,layerdeleteallempty,layer,delete
layerdeleteallhidden|advancedcommand|菜单命令/图层/图层操作|批量删除隐藏图层|批量删除隐藏图层,layerdeleteallhidden,layer,delete
layerchangevisiblealldraft|advancedcommand|菜单命令/图层/图层操作|切换所有草稿图层显示|切换所有草稿图层显示,layerchangevisiblealldraft,layer
layeroutmask|advancedcommand|菜单命令/图层/蒙版|选区外蒙版|选区外蒙版,layeroutmask,layer,mask
layerinmask|advancedcommand|菜单命令/图层/蒙版|选区内蒙版|选区内蒙版,layerinmask,layer,mask
layerdeletemask|advancedcommand|菜单命令/图层/蒙版|删除蒙版|删除蒙版,layerdeletemask,layer,mask,delete
layerapplymask|advancedcommand|菜单命令/图层/蒙版|应用图层蒙版|应用图层蒙版,layerapplymask,layer,mask,apply
layervisiblemask|advancedcommand|菜单命令/图层/蒙版|启用蒙版|启用蒙版,layervisiblemask,layer,mask
layershowmaskarea|advancedcommand|菜单命令/图层/蒙版|显示蒙版范围|显示蒙版范围,layershowmaskarea,layer,mask
layerlinkmask|advancedcommand|菜单命令/图层/蒙版|将蒙版链接到图层|将蒙版链接到图层,layerlinkmask,layer,mask
layerselectfromruler|advancedcommand|菜单命令/图层/尺子与格子框|从尺子载入选区|从尺子载入选区,layerselectfromruler,layer,select
layerdrawonruler|advancedcommand|菜单命令/图层/尺子与格子框|沿着尺子描画|沿着尺子描画,layerdrawonruler,layer
layermakerulerfromvector|advancedcommand|菜单命令/图层/尺子与格子框|从矢量创建尺子|从矢量创建尺子,layermakerulerfromvector,layer
layerdeleteruler|advancedcommand|菜单命令/图层/尺子与格子框|删除尺子|删除尺子,layerdeleteruler,layer,delete
layervisibleruler|advancedcommand|菜单命令/图层/尺子与格子框|显示尺子|显示尺子,layervisibleruler,layer
layerlinkruler|advancedcommand|菜单命令/图层/尺子与格子框|将尺子链接到图层|将尺子链接到图层,layerlinkruler,layer
layeraddperspectiveruler|advancedcommand|菜单命令/图层/尺子与格子框|创建透视尺|创建透视尺,layeraddperspectiveruler,layer
layercutcomicframe|advancedcommand|菜单命令/图层/尺子与格子框|均匀分割格子框|均匀分割格子框,layercutcomicframe,layer,cut
layerunitecomicframe|advancedcommand|菜单命令/图层/尺子与格子框|合并格子框|合并格子框,layerunitecomicframe,layer
layerrulerrangecanvas|advancedcommand|菜单命令/图层/尺子与格子框|在所有图层中显示|在所有图层中显示,layerrulerrangecanvas,layer,canvas
layerrulerrangefolder|advancedcommand|菜单命令/图层/尺子与格子框|在同一图层组中显示|在同一图层组中显示,layerrulerrangefolder,layer,folder
layerrulerrangelayer|advancedcommand|菜单命令/图层/尺子与格子框|仅在正在编辑时显示|仅在正在编辑时显示,layerrulerrangelayer,layer
layerchangeguidemove|advancedcommand|菜单命令/图层/尺子与格子框|将参考线链接到尺子|将参考线链接到尺子,layerchangeguidemove,layer
linkobjectnewexternal|advancedcommand|菜单命令/图层/文件对象|新建外部文件对象|新建外部文件对象,linkobjectnewexternal,new
linkobjectimportexternalfromclipboard|advancedcommand|菜单命令/图层/文件对象|粘贴为文件对象|粘贴为文件对象,linkobjectimportexternalfromclipboard,import
linkobjectchangeexternalfilepath|advancedcommand|菜单命令/图层/文件对象|变更文件对象的文件|变更文件对象的文件,linkobjectchangeexternalfilepath,file
linkobjectopenexternal|advancedcommand|菜单命令/图层/文件对象|打开文件对象的文件|打开文件对象的文件,linkobjectopenexternal,open
linkobjectopenexternalfolder|advancedcommand|菜单命令/图层/文件对象|打开文件对象所在位置|打开文件对象所在位置,linkobjectopenexternalfolder,open,folder
linkobjectupdateexternal|advancedcommand|菜单命令/图层/文件对象|刷新文件对象|刷新文件对象,linkobjectupdateexternal
linkobjectupdateexternalall|advancedcommand|菜单命令/图层/文件对象|刷新所有文件对象|刷新所有文件对象,linkobjectupdateexternalall
layerchangereferlayer|advancedcommand|菜单命令/图层/图层设置|设置为参照图层|设置为参照图层,layerchangereferlayer,layer
layerchangedraftlayer|advancedcommand|菜单命令/图层/图层设置|设置为草稿图层|设置为草稿图层,layerchangedraftlayer,layer
layerchangebelowclip|advancedcommand|菜单命令/图层/图层设置|用下一图层剪裁|用下一图层剪裁,layerchangebelowclip,layer
layerlocklayer|advancedcommand|菜单命令/图层/图层设置|锁定图层|锁定图层,layerlocklayer,layer,lock
layerlockalpha|advancedcommand|菜单命令/图层/图层设置|锁定透明像素|锁定透明像素,layerlockalpha,layer,lock
layervisiblelayer|advancedcommand|菜单命令/图层/图层设置|显示图层|显示图层,layervisiblelayer,layer
layerchangename|advancedcommand|菜单命令/图层/图层设置|重命名图层|重命名图层,layerchangename,layer
layernoticeableparent|advancedcommand|菜单命令/图层/图层设置|在上级图层组中显示面板颜色|在上级图层组中显示面板颜色,layernoticeableparent,layer
layernoticeablecanvas|advancedcommand|菜单命令/图层/图层设置|在画布中显示面板颜色|在画布中显示面板颜色,layernoticeablecanvas,layer,canvas
layerdetailsettings|advancedcommand|菜单命令/图层/图层设置|高级设置|高级设置,layerdetailsettings,layer
layerselectfromlayernew|advancedcommand|菜单命令/图层/从图层载入选区|新建选区|新建选区,layerselectfromlayernew,new,layer,select
layerselectfromlayeradd|advancedcommand|菜单命令/图层/从图层载入选区|添加到选区|添加到选区,layerselectfromlayeradd,layer,select
layerselectfromlayersubtract|advancedcommand|菜单命令/图层/从图层载入选区|从选区中减去|从选区中减去,layerselectfromlayersubtract,layer,select
layerselectfromlayermultiply|advancedcommand|菜单命令/图层/从图层载入选区|与选区交叉|与选区交叉,layerselectfromlayermultiply,layer,select
layerrasterize|advancedcommand|菜单命令/图层/合并与转换|栅格化|栅格化,layerrasterize,layer
layerconvert|advancedcommand|菜单命令/图层/合并与转换|转换图层|转换图层,layerconvert,layer
layerltconvert|advancedcommand|菜单命令/图层/合并与转换|LT 转换图层|LT 转换图层,layerltconvert,layer
layercarboncopylayer|advancedcommand|菜单命令/图层/合并与转换|向下转写|向下转写,layercarboncopylayer,layer,copy
layermergelowerlayer|advancedcommand|菜单命令/图层/合并与转换|向下合并|向下合并,layermergelowerlayer,layer
layermergeselectedlayer|advancedcommand|菜单命令/图层/合并与转换|合并所选图层|合并所选图层,layermergeselectedlayer,layer,select
layermergevisiblelayer|advancedcommand|菜单命令/图层/合并与转换|合并可见图层|合并可见图层,layermergevisiblelayer,layer
layermergevisiblelayercopy|advancedcommand|菜单命令/图层/合并与转换|盖印可见图层|盖印可见图层,layermergevisiblelayercopy,layer,copy
layermergealllayer|advancedcommand|菜单命令/图层/合并与转换|拼合图像|拼合图像,layermergealllayer,layer
layerordertop|advancedcommand|菜单命令/图层/排列|置为顶层|置为顶层,layerordertop,layer
layerorderup|advancedcommand|菜单命令/图层/排列|前移一层|前移一层,layerorderup,layer
layerorderdown|advancedcommand|菜单命令/图层/排列|后移一层|后移一层,layerorderdown,layer
layerorderbottom|advancedcommand|菜单命令/图层/排列|置为底层|置为底层,layerorderbottom,layer
layerselectupperlayer|advancedcommand|菜单命令/图层/选择|上一个图层|上一个图层,上一图层,选择上一图层,layerselectupperlayer,layer,select
layerselectlowerlayer|advancedcommand|菜单命令/图层/选择|下一个图层|下一个图层,下一图层,选择下一图层,layerselectlowerlayer,layer,select
selectall|basiccommand|菜单命令/选区|全选|全选,selectall,select
selectdeselect|advancedcommand|菜单命令/选区|取消选择|取消选择,selectdeselect,select
selectreselect|advancedcommand|菜单命令/选区|重新选择|重新选择,selectreselect,select
selectinvert|advancedcommand|菜单命令/选区|反向选择|反向选择,selectinvert,select
selectexpand|advancedcommand|菜单命令/选区|扩展选区|扩展选区,selectexpand,select
selectreduce|advancedcommand|菜单命令/选区|收缩选区|收缩选区,selectreduce,select
selectblur|advancedcommand|菜单命令/选区|羽化|羽化,selectblur,select
selectcolor|advancedcommand|菜单命令/选区|色彩范围|色彩范围,selectcolor,select,color
selectvectorinselectarea|advancedcommand|菜单命令/选区|选择与选区交叉的矢量|选择与选区交叉的矢量,selectvectorinselectarea,select
selectvectorinselectareawhole|advancedcommand|菜单命令/选区|选择包含在选区内的矢量|选择包含在选区内的矢量,selectvectorinselectareawhole,select
selectquickmask|advancedcommand|菜单命令/选区|快速蒙版|快速蒙版,selectquickmask,select,mask
selecttostock|advancedcommand|菜单命令/选区|存储选区|存储选区,selecttostock,select
selectfromstock|advancedcommand|菜单命令/选区|恢复选区|恢复选区,selectfromstock,select
viewangleandreversereset|advancedcommand|菜单命令/视图/旋转与翻转|复位旋转/翻转|复位旋转/翻转,viewangleandreversereset,view,reset
viewrotate0|advancedcommand|菜单命令/视图/旋转与翻转|重置旋转|重置旋转,viewrotate0,view,rotate
viewrotate90|advancedcommand|菜单命令/视图/旋转与翻转|旋转 90 度|旋转 90 度,viewrotate90,view,rotate
viewrotate180|advancedcommand|菜单命令/视图/旋转与翻转|旋转 180 度|旋转 180 度,viewrotate180,view,rotate
viewrotate270|advancedcommand|菜单命令/视图/旋转与翻转|旋转 270 度|旋转 270 度,viewrotate270,view,rotate
viewreversehorz|advancedcommand|菜单命令/视图/旋转与翻转|左右反转|左右反转,水平翻转,水平镜像,翻转显示,viewreversehorz,view
viewreversevert|advancedcommand|菜单命令/视图/旋转与翻转|上下反转|上下反转,垂直翻转,垂直镜像,翻转显示,viewreversevert,view
viewrotateleft|advancedcommand|菜单命令/视图/旋转与翻转|逆时针旋转|逆时针旋转,viewrotateleft,view,rotate
viewrotateright|advancedcommand|菜单命令/视图/旋转与翻转|顺时针旋转|顺时针旋转,viewrotateright,view,rotate
viewzoomin|advancedcommand|菜单命令/视图/缩放与显示|放大|放大,viewzoomin,view,zoom
viewzoomout|advancedcommand|菜单命令/视图/缩放与显示|缩小|缩小,viewzoomout,view,zoom
viewpixelsize|advancedcommand|菜单命令/视图/缩放与显示|100%|100%,viewpixelsize,view
view200percentsize|advancedcommand|菜单命令/视图/缩放与显示|200%|200%,view200percentsize,view
viewwholesize|advancedcommand|菜单命令/视图/缩放与显示|适合屏幕|适合屏幕,viewwholesize,view
viewreset|advancedcommand|菜单命令/视图/缩放与显示|复位显示|复位显示,viewreset,view,reset
viewfitting|advancedcommand|菜单命令/视图/缩放与显示|适合导航器|适合导航器,viewfitting,view
viewprintsize|advancedcommand|菜单命令/视图/缩放与显示|打印尺寸|打印尺寸,viewprintsize,view,print
viewscrollbar|advancedcommand|菜单命令/视图/显示项目|滚动条|滚动条,viewscrollbar,view
selectshow|advancedcommand|菜单命令/视图/显示项目|选区边缘|选区边缘,selectshow,select
viewselectlauncher|advancedcommand|菜单命令/视图/显示项目|选区浮动工具栏|选区浮动工具栏,viewselectlauncher,select,view
viewselectlaunchersetting|advancedcommand|菜单命令/视图/显示项目|选区浮动工具栏设置|选区浮动工具栏设置,viewselectlaunchersetting,select,view
viewtransformlauncher|advancedcommand|菜单命令/视图/显示项目|变换浮动工具栏|变换浮动工具栏,viewtransformlauncher,view
viewtextobjectlauncher|advancedcommand|菜单命令/视图/显示项目|文本浮动工具栏|文本浮动工具栏,viewtextobjectlauncher,view
view3dobjectlauncher|advancedcommand|菜单命令/视图/显示项目|对象浮动工具栏|对象浮动工具栏,view3dobjectlauncher,view
viewgrid|advancedcommand|菜单命令/视图/显示项目|网格|网格,viewgrid,view
viewrulerbar|advancedcommand|菜单命令/视图/显示项目|标尺|标尺,viewrulerbar,view
viewgridsetting|advancedcommand|菜单命令/视图/显示项目|网格/标尺设置|网格/标尺设置,viewgridsetting,view
viewcropframe|advancedcommand|菜单命令/视图/显示项目|裁切标记/基本框|裁切标记/基本框,viewcropframe,view
viewcropframesetting|advancedcommand|菜单命令/视图/显示项目|裁切标记/基本框设置|裁切标记/基本框设置,viewcropframesetting,view
viewsafeframe|advancedcommand|菜单命令/视图/显示项目|安全线|安全线,viewsafeframe,view
viewwebtoonframe|advancedcommand|菜单命令/视图/显示项目|条漫显示框|条漫显示框,viewwebtoonframe,view
viewwebtoonframesetting|advancedcommand|菜单命令/视图/显示项目|条漫显示框设置|条漫显示框设置,viewwebtoonframesetting,view
viewstoryinfo|advancedcommand|菜单命令/视图/显示项目|故事信息|故事信息,viewstoryinfo,view
viewpaper|advancedcommand|菜单命令/视图/显示项目|纸张|纸张,viewpaper,view
viewtoneareaselect|advancedcommand|菜单命令/视图/显示项目|显示所选网点区域|显示所选网点区域,viewtoneareaselect,select,view
viewtoneareaall|advancedcommand|菜单命令/视图/显示项目|显示所有网点区域|显示所有网点区域,viewtoneareaall,view
viewtoneareaimage|advancedcommand|菜单命令/视图/显示项目|包含图像素材区域|包含图像素材区域,viewtoneareaimage,view
viewvectorcoreselectedlayer|advancedcommand|菜单命令/视图/矢量中心线|显示所选图层的矢量中心线|显示所选图层的矢量中心线,viewvectorcoreselectedlayer,layer,select,view
viewvectorcorealllayer|advancedcommand|菜单命令/视图/矢量中心线|显示所有图层的矢量中心线|显示所有图层的矢量中心线,viewvectorcorealllayer,layer,view
viewvectorcoreshowedge|advancedcommand|菜单命令/视图/矢量中心线|显示矢量中心线边缘|显示矢量中心线边缘,viewvectorcoreshowedge,view
viewvectorcoreshowvertex|advancedcommand|菜单命令/视图/矢量中心线|显示矢量中心线顶点|显示矢量中心线顶点,viewvectorcoreshowvertex,view
animationplaydisplayfps|advancedcommand|菜单命令/视图/显示项目|显示播放帧率|显示播放帧率,animationplaydisplayfps,animation
viewshowsnapguideline|advancedcommand|菜单命令/视图/吸附|显示吸附参考线|显示吸附参考线,viewshowsnapguideline,view
viewsnapruler|advancedcommand|菜单命令/视图/吸附|对齐到尺规|对齐到尺规,viewsnapruler,view
viewsnapspecialruler|advancedcommand|菜单命令/视图/吸附|对齐到特殊尺规|对齐到特殊尺规,viewsnapspecialruler,view
viewsnapgrid|advancedcommand|菜单命令/视图/吸附|对齐到网格|对齐到网格,viewsnapgrid,view
viewtogglespecialrulersnap|advancedcommand|菜单命令/视图/吸附|切换特殊尺规吸附|切换特殊尺规吸附,viewtogglespecialrulersnap,view
viewsnapcanvas|advancedcommand|菜单命令/视图/吸附|对齐到画布|对齐到画布,viewsnapcanvas,view,canvas
viewonlycomicframesnaptocanvas|advancedcommand|菜单命令/视图/吸附|格子框与基本框仅吸附格子框|格子框与基本框仅吸附格子框,viewonlycomicframesnaptocanvas,view,canvas
viewsnapobject|advancedcommand|菜单命令/视图/吸附|对齐到对象|对齐到对象,viewsnapobject,view
viewsnapcontrolpoint|advancedcommand|菜单命令/视图/吸附|对齐到控制点|对齐到控制点,viewsnapcontrolpoint,view
viewcolorpreviewsetting|advancedcommand|菜单命令/视图/颜色预览|预览设置|预览设置,viewcolorpreviewsetting,view,color
viewcolorpreview|advancedcommand|菜单命令/视图/颜色预览|预览|预览,viewcolorpreview,view,color
colorfilterapplycurrentlayer|advancedcommand|菜单命令/滤镜/彩色滤镜|将彩色滤镜应用到当前图层|将彩色滤镜应用到当前图层,colorfilterapplycurrentlayer,layer,filter,color,apply
colorfilterapplynewmergedlayer|advancedcommand|菜单命令/滤镜/彩色滤镜|将彩色滤镜应用到新建拼合图层|将彩色滤镜应用到新建拼合图层,colorfilterapplynewmergedlayer,new,layer,filter,color,apply
filtergalleryapplycurrentlayer|advancedcommand|菜单命令/滤镜/滤镜库|将滤镜库应用到当前图层|将滤镜库应用到当前图层,filtergalleryapplycurrentlayer,layer,filter,apply
filtergalleryapplynewmergedlayer|advancedcommand|菜单命令/滤镜/滤镜库|将滤镜库应用到新建拼合图层|将滤镜库应用到新建拼合图层,filtergalleryapplynewmergedlayer,new,layer,filter,apply
A5D328ED-FB51-4470-8304-429C2A69D9D5|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 A5D328ED）|滤镜效果命令（ID前缀 A5D328ED）,未识别的内置滤镜,filter effect,A5D328ED-FB51-4470-8304-429C2A69D9D5,A5D328ED
4836EAFB-2B86-4DF4-BE77-8FA8E3E61CF5|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 4836EAFB）|滤镜效果命令（ID前缀 4836EAFB）,未识别的内置滤镜,filter effect,4836EAFB-2B86-4DF4-BE77-8FA8E3E61CF5,4836EAFB
47DDBD18-3CAB-4120-8A84-7299B721C110|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 47DDBD18）|滤镜效果命令（ID前缀 47DDBD18）,未识别的内置滤镜,filter effect,47DDBD18-3CAB-4120-8A84-7299B721C110,47DDBD18
0E97B641-1195-4701-B64C-CFCB0339F492|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 0E97B641）|滤镜效果命令（ID前缀 0E97B641）,未识别的内置滤镜,filter effect,0E97B641-1195-4701-B64C-CFCB0339F492,0E97B641
filterdropshadow|advancedcommand|菜单命令/滤镜/滤镜效果|投影阴影|投影阴影,filterdropshadow,filter
B6B99D19-F9EF-4237-ABC2-9B237B2EB848|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 B6B99D19）|滤镜效果命令（ID前缀 B6B99D19）,未识别的内置滤镜,filter effect,B6B99D19-F9EF-4237-ABC2-9B237B2EB848,B6B99D19
filtercrystalize|advancedcommand|菜单命令/滤镜/滤镜效果|水晶|水晶,filtercrystalize,filter
22749948-67EB-83FD-F925-B86EE35A0A4C|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 22749948）|滤镜效果命令（ID前缀 22749948）,未识别的内置滤镜,filter effect,22749948-67EB-83FD-F925-B86EE35A0A4C,22749948
filterinflate|advancedcommand|菜单命令/滤镜/滤镜效果|浮雕|浮雕,膨胀,Inflate,filterinflate,filter
filtergloweffect|advancedcommand|菜单命令/滤镜/滤镜效果|发光效果|发光效果,filtergloweffect,filter
6E6BB04E-DB56-486A-9BA8-217489444B43|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 6E6BB04E）|滤镜效果命令（ID前缀 6E6BB04E）,未识别的内置滤镜,filter effect,6E6BB04E-DB56-486A-9BA8-217489444B43,6E6BB04E
56411210-89BC-4C58-BBE3-39505CF36C14|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 56411210）|滤镜效果命令（ID前缀 56411210）,未识别的内置滤镜,filter effect,56411210-89BC-4C58-BBE3-39505CF36C14,56411210
4CA35092-43E2-4E6F-AB2F-D8FEB6FD3B10|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 4CA35092）|滤镜效果命令（ID前缀 4CA35092）,未识别的内置滤镜,filter effect,4CA35092-43E2-4E6F-AB2F-D8FEB6FD3B10,4CA35092
9BD87AF0-9E0F-4F7F-8DB4-666E860095A7|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 9BD87AF0）|滤镜效果命令（ID前缀 9BD87AF0）,未识别的内置滤镜,filter effect,9BD87AF0-9E0F-4F7F-8DB4-666E860095A7,9BD87AF0
EAB74AE0-BE07-4805-9B28-9D66C8131A3B|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 EAB74AE0）|滤镜效果命令（ID前缀 EAB74AE0）,未识别的内置滤镜,filter effect,EAB74AE0-BE07-4805-9B28-9D66C8131A3B,EAB74AE0
6A7C9A68-5092-4931-B276-AD7F7F2FFCB2|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 6A7C9A68）|滤镜效果命令（ID前缀 6A7C9A68）,未识别的内置滤镜,filter effect,6A7C9A68-5092-4931-B276-AD7F7F2FFCB2,6A7C9A68
92015820-D5B9-44D4-81B6-1F674762E420|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 92015820）|滤镜效果命令（ID前缀 92015820）,未识别的内置滤镜,filter effect,92015820-D5B9-44D4-81B6-1F674762E420,92015820
738160AE-D9F7-4602-ABFD-AE56A3F22845|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 738160AE）|滤镜效果命令（ID前缀 738160AE）,未识别的内置滤镜,filter effect,738160AE-D9F7-4602-ABFD-AE56A3F22845,738160AE
F936AB93-B304-41c9-B384-8B8B2D84DE32|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 F936AB93）|滤镜效果命令（ID前缀 F936AB93）,未识别的内置滤镜,filter effect,F936AB93-B304-41c9-B384-8B8B2D84DE32,F936AB93
817B0750-7C8B-495e-A3B5-F0C3D64CF83E|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 817B0750）|滤镜效果命令（ID前缀 817B0750）,未识别的内置滤镜,filter effect,817B0750-7C8B-495e-A3B5-F0C3D64CF83E,817B0750
1017C838-101A-426A-89B3-BD0F5E4F6AE0|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 1017C838）|滤镜效果命令（ID前缀 1017C838）,未识别的内置滤镜,filter effect,1017C838-101A-426A-89B3-BD0F5E4F6AE0,1017C838
filterlensblur|advancedcommand|菜单命令/滤镜/滤镜效果|镜头模糊|镜头模糊,filterlensblur,filter
FFD22A25-ABB3-4fdf-A6F2-596CC0E24BEF|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 FFD22A25）|滤镜效果命令（ID前缀 FFD22A25）,未识别的内置滤镜,filter effect,FFD22A25-ABB3-4fdf-A6F2-596CC0E24BEF,FFD22A25
D92E3DA1-C2B9-4672-A111-D9F26D8B5E84|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 D92E3DA1）|滤镜效果命令（ID前缀 D92E3DA1）,未识别的内置滤镜,filter effect,D92E3DA1-C2B9-4672-A111-D9F26D8B5E84,D92E3DA1
DB5520C9-7FF5-4DF9-94BF-B954D7953F80|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 DB5520C9）|滤镜效果命令（ID前缀 DB5520C9）,未识别的内置滤镜,filter effect,DB5520C9-7FF5-4DF9-94BF-B954D7953F80,DB5520C9
4978F442-8282-4C19-B3D9-051B31B895D2|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 4978F442）|滤镜效果命令（ID前缀 4978F442）,未识别的内置滤镜,filter effect,4978F442-8282-4C19-B3D9-051B31B895D2,4978F442
EDFA749F-F598-4DB7-8C42-41A547A7A137|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 EDFA749F）|滤镜效果命令（ID前缀 EDFA749F）,未识别的内置滤镜,filter effect,EDFA749F-F598-4DB7-8C42-41A547A7A137,EDFA749F
0180A60C-2EBE-4516-B5C5-28C3B14F0D33|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 0180A60C）|滤镜效果命令（ID前缀 0180A60C）,未识别的内置滤镜,filter effect,0180A60C-2EBE-4516-B5C5-28C3B14F0D33,0180A60C
1CECABF3-ECF1-4CF1-95A3-114ABC37C6FE|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 1CECABF3）|滤镜效果命令（ID前缀 1CECABF3）,未识别的内置滤镜,filter effect,1CECABF3-ECF1-4CF1-95A3-114ABC37C6FE,1CECABF3
D5009D0B-D127-42DE-8E83-D9CC6E8532F1|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 D5009D0B）|滤镜效果命令（ID前缀 D5009D0B）,未识别的内置滤镜,filter effect,D5009D0B-D127-42DE-8E83-D9CC6E8532F1,D5009D0B
21806310-75C4-4B6D-8166-DF5EB6195FAF|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 21806310）|滤镜效果命令（ID前缀 21806310）,未识别的内置滤镜,filter effect,21806310-75C4-4B6D-8166-DF5EB6195FAF,21806310
D09AB76D-E431-4558-9802-D4F01740DEC5|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 D09AB76D）|滤镜效果命令（ID前缀 D09AB76D）,未识别的内置滤镜,filter effect,D09AB76D-E431-4558-9802-D4F01740DEC5,D09AB76D
165648D7-FD46-4973-9904-79BD041F73A5|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 165648D7）|滤镜效果命令（ID前缀 165648D7）,未识别的内置滤镜,filter effect,165648D7-FD46-4973-9904-79BD041F73A5,165648D7
802AB69C-F7E9-4805-AEAE-10C3A1C8746A|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 802AB69C）|滤镜效果命令（ID前缀 802AB69C）,未识别的内置滤镜,filter effect,802AB69C-F7E9-4805-AEAE-10C3A1C8746A,802AB69C
0D4C7411-9AB4-4D72-8205-C905B0B0E073|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 0D4C7411）|滤镜效果命令（ID前缀 0D4C7411）,未识别的内置滤镜,filter effect,0D4C7411-9AB4-4D72-8205-C905B0B0E073,0D4C7411
DA6B4438-A90C-4B94-AD49-9CC52F7EAD7A|advancedcommand|其他/待确认/滤镜|滤镜效果命令（ID前缀 DA6B4438）|滤镜效果命令（ID前缀 DA6B4438）,未识别的内置滤镜,filter effect,DA6B4438-A90C-4B94-AD49-9CC52F7EAD7A,DA6B4438
windownewwindow|advancedcommand|菜单命令/窗口/排列|新建窗口|新建窗口,windownewwindow,new,window
windowarrangecascade|advancedcommand|菜单命令/窗口/排列|层叠|层叠,windowarrangecascade,window
windowarrangetiled|advancedcommand|菜单命令/窗口/排列|平铺|平铺,windowarrangetiled,window
windowworkspaceinit|advancedcommand|菜单命令/窗口/工作区|复位工作区|复位工作区,windowworkspaceinit,window
windowworkspacev4minor2init|advancedcommand|菜单命令/窗口/工作区|复位为 Ver.4.2 基本布局|复位为 Ver.4.2 基本布局,windowworkspacev4minor2init,window
windowregisterworkspace|advancedcommand|菜单命令/窗口/工作区|注册工作区|注册工作区,windowregisterworkspace,window
windowregisterworkspacematerial|advancedcommand|菜单命令/窗口/工作区|将工作区注册为素材|将工作区注册为素材,windowregisterworkspacematerial,window
windowfindworkspacematerial|advancedcommand|菜单命令/窗口/工作区|搜索工作区素材|搜索工作区素材,windowfindworkspacematerial,window
windowmanageworkspace|advancedcommand|菜单命令/窗口/工作区|管理工作区|管理工作区,windowmanageworkspace,window
windowworkspacereadsetting|advancedcommand|菜单命令/窗口/工作区|工作区导入设置|工作区导入设置,windowworkspacereadsetting,window
windowresetworkspace|advancedcommand|菜单命令/窗口/工作区|重新载入工作区|重新载入工作区,windowresetworkspace,window,reset
windowshowtoolbar|advancedcommand|菜单命令/窗口/面板|命令栏|命令栏,命令栏面板,windowshowtoolbar,tool,window
windowshowquickaccesspalette|advancedcommand|菜单命令/窗口/面板|快速访问|快速访问,快速访问面板,windowshowquickaccesspalette,window,palette,quickaccess
windowshowtoolpalette|advancedcommand|菜单命令/窗口/面板|工具|工具,工具面板,windowshowtoolpalette,tool,window,palette
windowshowsubtoolpalette|advancedcommand|菜单命令/窗口/面板|子工具|子工具,子工具面板,windowshowsubtoolpalette,tool,window,palette,subtool
windowshowtooloptionpalette|advancedcommand|菜单命令/窗口/面板|工具属性|工具属性,工具属性面板,windowshowtooloptionpalette,tool,window,palette
windowshowtoolsliderpalette|advancedcommand|菜单命令/窗口/面板|工具滑块|工具滑块,工具滑块面板,windowshowtoolsliderpalette,tool,window,palette
windowshowbrushsizepalette|advancedcommand|菜单命令/窗口/面板|笔刷尺寸|笔刷尺寸,笔刷尺寸面板,windowshowbrushsizepalette,brush,window,palette
windowshowtooldetailpalette|advancedcommand|菜单命令/窗口/面板|工具高级选项|工具高级选项,工具高级选项面板,windowshowtooldetailpalette,tool,window,palette
windowshowcolorcirclepalette|advancedcommand|菜单命令/窗口/面板|色轮|色轮,色轮面板,windowshowcolorcirclepalette,window,palette,color
windowshowcolorsliderpalette|advancedcommand|菜单命令/窗口/面板|颜色滑块|颜色滑块,颜色滑块面板,windowshowcolorsliderpalette,window,palette,color
windowshowcolorsetpalette|advancedcommand|菜单命令/窗口/面板|色板|色板,色板面板,windowshowcolorsetpalette,window,palette,color
windowshowcolorblendpalette|advancedcommand|菜单命令/窗口/面板|中间色|中间色,中间色面板,windowshowcolorblendpalette,window,palette,color
windowshowcolorguidepalette|advancedcommand|菜单命令/窗口/面板|近似色|近似色,近似色面板,windowshowcolorguidepalette,window,palette,color
windowshowcolorhistorypalette|advancedcommand|菜单命令/窗口/面板|颜色历史记录|颜色历史记录,颜色历史记录面板,windowshowcolorhistorypalette,window,palette,color,history
windowshowmixpalette|advancedcommand|菜单命令/窗口/面板|混色|混色,混色面板,windowshowmixpalette,window,palette
windowshowlayerorderpalette|advancedcommand|菜单命令/窗口/面板|图层|图层,图层面板,windowshowlayerorderpalette,layer,window,palette
windowshowlayerfindpalette|advancedcommand|菜单命令/窗口/面板|图层搜索|图层搜索,图层搜索面板,windowshowlayerfindpalette,layer,window,palette
windowshowlayerpropertypalette|advancedcommand|菜单命令/窗口/面板|图层属性|图层属性,图层属性面板,windowshowlayerpropertypalette,layer,window,palette
windowshowlayercomppalette|advancedcommand|菜单命令/窗口/面板|图层复合|图层复合,图层复合面板,windowshowlayercomppalette,layer,window,palette
windowshowlighttablepalette|advancedcommand|菜单命令/窗口/面板|透写台|透写台,透写台面板,windowshowlighttablepalette,window,palette,lighttable
windowshowtimelinepalette|advancedcommand|菜单命令/窗口/面板|时间轴|时间轴,时间轴面板,windowshowtimelinepalette,window,palette
windowshowmultiviewpalette|advancedcommand|菜单命令/窗口/面板|四面图|四面图,四面图面板,windowshowmultiviewpalette,view,window,palette
windowshownavigatorpalette|advancedcommand|菜单命令/窗口/面板|导航器|导航器,导航器面板,windowshownavigatorpalette,window,palette
windowshowsubviewpalette|advancedcommand|菜单命令/窗口/面板|辅助视图|辅助视图,辅助视图面板,windowshowsubviewpalette,view,window,palette
windowshowhistorypalette|advancedcommand|菜单命令/窗口/面板|历史记录|历史记录,历史记录面板,windowshowhistorypalette,window,palette,history
windowshowactionpalette|advancedcommand|菜单命令/窗口/面板|自动动作|自动动作,自动动作面板,windowshowactionpalette,window,palette
windowshowmemoryinfopalette|advancedcommand|菜单命令/窗口/面板|信息|信息,信息面板,windowshowmemoryinfopalette,window,palette
windowshowitembankpalette|advancedcommand|菜单命令/窗口/面板|道具库|道具库,道具库面板,windowshowitembankpalette,window,palette
windowshowaligndistributepalette|advancedcommand|菜单命令/窗口/面板|对齐·分布|对齐·分布,对齐·分布面板,windowshowaligndistributepalette,window,palette
windowshowmaterialpalette1|advancedcommand|菜单命令/窗口/面板|素材 1|素材 1,素材面板1,windowshowmaterialpalette1,window,palette
windowshowmaterialpalette2|advancedcommand|菜单命令/窗口/面板|素材 2|素材 2,素材面板2,windowshowmaterialpalette2,window,palette
windowshowmaterialpalette3|advancedcommand|菜单命令/窗口/面板|素材 3|素材 3,素材面板3,windowshowmaterialpalette3,window,palette
windowshowmaterialpalette4|advancedcommand|菜单命令/窗口/面板|素材 4|素材 4,素材面板4,windowshowmaterialpalette4,window,palette
windowshowmaterialpalette5|advancedcommand|菜单命令/窗口/面板|素材 5|素材 5,素材面板5,windowshowmaterialpalette5,window,palette
windowshowmaterialpalette6|advancedcommand|菜单命令/窗口/面板|素材 6|素材 6,素材面板6,windowshowmaterialpalette6,window,palette
windowshowmaterialpalette7|advancedcommand|菜单命令/窗口/面板|素材 7|素材 7,素材面板7,windowshowmaterialpalette7,window,palette
windowshowmaterialpalette8|advancedcommand|菜单命令/窗口/面板|素材 8|素材 8,素材面板8,windowshowmaterialpalette8,window,palette
windowshowmaterialpalette9|advancedcommand|菜单命令/窗口/面板|素材 9|素材 9,素材面板9,windowshowmaterialpalette9,window,palette
windowshowmaterialpalette10|advancedcommand|菜单命令/窗口/面板|素材 10|素材 10,素材面板10,windowshowmaterialpalette10,window,palette
windowautovisibleworktab|advancedcommand|菜单命令/窗口/面板设置|总是显示画布选项卡|总是显示画布选项卡,windowautovisibleworktab,window
windowlockdockwidth|advancedcommand|菜单命令/窗口/面板设置|固定面板停靠栏宽度|固定面板停靠栏宽度,windowlockdockwidth,window,lock
windowlockdockheight|advancedcommand|菜单命令/窗口/面板设置|固定面板停靠栏高度|固定面板停靠栏高度,windowlockdockheight,window,lock
windowlockpalettedragdrop|advancedcommand|菜单命令/窗口/面板设置|固定面板配置|固定面板配置,windowlockpalettedragdrop,window,palette,lock
applicationtilingmenu|advancedcommand|菜单命令/窗口/面板|应用平铺菜单|应用平铺菜单,平铺菜单,applicationtilingmenu
helponlinehowto|advancedcommand|菜单命令/帮助|使用指南|使用指南,helponlinehowto
helptutorial|advancedcommand|菜单命令/帮助|CLIP STUDIO PAINT 教程|CLIP STUDIO PAINT 教程,helptutorial
helpreleasenotes|advancedcommand|菜单命令/帮助|新功能·发行说明|新功能·发行说明,helpreleasenotes
helponlinemanual|advancedcommand|菜单命令/帮助|CLIP STUDIO PAINT 参考指南|CLIP STUDIO PAINT 参考指南,helponlinemanual
helponlinesupport|advancedcommand|菜单命令/帮助|CLIP STUDIO PAINT 支持|CLIP STUDIO PAINT 支持,helponlinesupport
applicationabout|advancedcommand|菜单命令/帮助|关于 CLIP STUDIO PAINT|关于 CLIP STUDIO PAINT,applicationabout
applicationversion|advancedcommand|菜单命令/帮助|版本信息|版本信息,applicationversion
windowbubblequickaccesspalette|advancedcommand|弹出式面板/窗口|弹出显示：快速访问|弹出显示：快速访问,快速访问弹出面板,windowbubblequickaccesspalette,window,palette,quickaccess,bubble
windowbubbletoolpalette|advancedcommand|弹出式面板/窗口|弹出显示：工具|弹出显示：工具,工具弹出面板,windowbubbletoolpalette,tool,window,palette,bubble
windowbubblesubtoolpalette|advancedcommand|弹出式面板/窗口|弹出显示：子工具|弹出显示：子工具,子工具弹出面板,windowbubblesubtoolpalette,tool,window,palette,subtool,bubble
windowbubbletooloptionpalette|advancedcommand|弹出式面板/窗口|弹出显示：工具属性|弹出显示：工具属性,工具属性弹出面板,windowbubbletooloptionpalette,tool,window,palette,bubble
windowbubbletoolsliderpalette|advancedcommand|弹出式面板/窗口|弹出显示：工具滑块|弹出显示：工具滑块,工具滑块弹出面板,windowbubbletoolsliderpalette,tool,window,palette,bubble
windowbubblebrushsizepalette|advancedcommand|弹出式面板/窗口|弹出显示：笔刷尺寸|弹出显示：笔刷尺寸,笔刷尺寸弹出面板,windowbubblebrushsizepalette,brush,window,palette,bubble
windowbubbletooldetailpalette|advancedcommand|弹出式面板/窗口|弹出显示：工具高级选项|弹出显示：工具高级选项,工具高级选项弹出面板,windowbubbletooldetailpalette,tool,window,palette,bubble
windowbubblecolorcirclepalette|advancedcommand|弹出式面板/窗口|弹出显示：色轮|弹出显示：色轮,色轮弹出面板,windowbubblecolorcirclepalette,window,palette,color,bubble
windowbubblecolorsliderpalette|advancedcommand|弹出式面板/窗口|弹出显示：颜色滑块|弹出显示：颜色滑块,颜色滑块弹出面板,windowbubblecolorsliderpalette,window,palette,color,bubble
windowbubblecolorsetpalette|advancedcommand|弹出式面板/窗口|弹出显示：色板|弹出显示：色板,色板弹出面板,windowbubblecolorsetpalette,window,palette,color,bubble
windowbubblecolorblendpalette|advancedcommand|弹出式面板/窗口|弹出显示：中间色|弹出显示：中间色,中间色弹出面板,windowbubblecolorblendpalette,window,palette,color,bubble
windowbubblecolorguidepalette|advancedcommand|弹出式面板/窗口|弹出显示：近似色|弹出显示：近似色,近似色弹出面板,windowbubblecolorguidepalette,window,palette,color,bubble
windowbubblecolorhistorypalette|advancedcommand|弹出式面板/窗口|弹出显示：颜色历史记录|弹出显示：颜色历史记录,颜色历史记录弹出面板,windowbubblecolorhistorypalette,window,palette,color,history,bubble
windowbubblemixpalette|advancedcommand|弹出式面板/窗口|弹出显示：混色|弹出显示：混色,混色弹出面板,windowbubblemixpalette,window,palette,bubble
windowbubblelayerorderpalette|advancedcommand|弹出式面板/窗口|弹出显示：图层|弹出显示：图层,图层弹出面板,windowbubblelayerorderpalette,layer,window,palette,bubble
windowbubblelayerfindpalette|advancedcommand|弹出式面板/窗口|弹出显示：图层搜索|弹出显示：图层搜索,图层搜索弹出面板,windowbubblelayerfindpalette,layer,window,palette,bubble
windowbubblelayerpropertypalette|advancedcommand|弹出式面板/窗口|弹出显示：图层属性|弹出显示：图层属性,图层属性弹出面板,windowbubblelayerpropertypalette,layer,window,palette,bubble
windowbubblelayercomppalette|advancedcommand|弹出式面板/窗口|弹出显示：图层复合|弹出显示：图层复合,图层复合弹出面板,windowbubblelayercomppalette,layer,window,palette,bubble
windowbubblelighttablepalette|advancedcommand|弹出式面板/窗口|弹出显示：透写台|弹出显示：透写台,透写台弹出面板,windowbubblelighttablepalette,window,palette,lighttable,bubble
windowbubbletimelinepalette|advancedcommand|弹出式面板/窗口|弹出显示：时间轴|弹出显示：时间轴,时间轴弹出面板,windowbubbletimelinepalette,window,palette,bubble
windowbubblemultiviewpalette|advancedcommand|弹出式面板/窗口|弹出显示：四面图|弹出显示：四面图,四面图弹出面板,windowbubblemultiviewpalette,view,window,palette,bubble
windowbubblenavigatorpalette|advancedcommand|弹出式面板/窗口|弹出显示：导航器|弹出显示：导航器,导航器弹出面板,windowbubblenavigatorpalette,window,palette,bubble
windowbubblesubviewpalette|advancedcommand|弹出式面板/窗口|弹出显示：辅助视图|弹出显示：辅助视图,辅助视图弹出面板,windowbubblesubviewpalette,view,window,palette,bubble
windowbubblehistorypalette|advancedcommand|弹出式面板/窗口|弹出显示：历史记录|弹出显示：历史记录,历史记录弹出面板,windowbubblehistorypalette,window,palette,history,bubble
windowbubbleactionpalette|advancedcommand|弹出式面板/窗口|弹出显示：自动动作|弹出显示：自动动作,自动动作弹出面板,windowbubbleactionpalette,window,palette,bubble
windowbubblememoryinfopalette|advancedcommand|弹出式面板/窗口|弹出显示：信息|弹出显示：信息,信息弹出面板,windowbubblememoryinfopalette,window,palette,bubble
windowbubbleitembankpalette|advancedcommand|弹出式面板/窗口|弹出显示：道具库|弹出显示：道具库,道具库弹出面板,windowbubbleitembankpalette,window,palette,bubble
windowbubblealigndistributepalette|advancedcommand|弹出式面板/窗口|弹出显示：对齐·分布|弹出显示：对齐·分布,对齐·分布弹出面板,windowbubblealigndistributepalette,window,palette,bubble
windowbubblematerialpalette1|advancedcommand|弹出式面板/窗口|弹出显示：素材 1|弹出显示：素材 1,windowbubblematerialpalette1,window,palette,bubble
windowbubblematerialpalette2|advancedcommand|弹出式面板/窗口|弹出显示：素材 2|弹出显示：素材 2,windowbubblematerialpalette2,window,palette,bubble
windowbubblematerialpalette3|advancedcommand|弹出式面板/窗口|弹出显示：素材 3|弹出显示：素材 3,windowbubblematerialpalette3,window,palette,bubble
windowbubblematerialpalette4|advancedcommand|弹出式面板/窗口|弹出显示：素材 4|弹出显示：素材 4,windowbubblematerialpalette4,window,palette,bubble
windowbubblematerialpalette5|advancedcommand|弹出式面板/窗口|弹出显示：素材 5|弹出显示：素材 5,windowbubblematerialpalette5,window,palette,bubble
windowbubblematerialpalette6|advancedcommand|弹出式面板/窗口|弹出显示：素材 6|弹出显示：素材 6,windowbubblematerialpalette6,window,palette,bubble
windowbubblematerialpalette7|advancedcommand|弹出式面板/窗口|弹出显示：素材 7|弹出显示：素材 7,windowbubblematerialpalette7,window,palette,bubble
windowbubblematerialpalette8|advancedcommand|弹出式面板/窗口|弹出显示：素材 8|弹出显示：素材 8,windowbubblematerialpalette8,window,palette,bubble
windowbubblematerialpalette9|advancedcommand|弹出式面板/窗口|弹出显示：素材 9|弹出显示：素材 9,windowbubblematerialpalette9,window,palette,bubble
windowbubblematerialpalette10|advancedcommand|弹出式面板/窗口|弹出显示：素材 10|弹出显示：素材 10,windowbubblematerialpalette10,window,palette,bubble
phonebubblequickaccesspalette|advancedcommand|弹出式面板/手机|手机弹出：快速访问|手机弹出：快速访问,快速访问手机弹出面板,phonebubblequickaccesspalette,palette,quickaccess,bubble
phonebubbletoolpalette|advancedcommand|弹出式面板/手机|手机弹出：工具|手机弹出：工具,工具手机弹出面板,phonebubbletoolpalette,tool,palette,bubble
phonebubblesubtoolpalette|advancedcommand|弹出式面板/手机|手机弹出：子工具|手机弹出：子工具,子工具手机弹出面板,phonebubblesubtoolpalette,tool,palette,subtool,bubble
phonebubbletooloptionpalette|advancedcommand|弹出式面板/手机|手机弹出：工具属性|手机弹出：工具属性,工具属性手机弹出面板,phonebubbletooloptionpalette,tool,palette,bubble
phonebubblebrushsizepalette|advancedcommand|弹出式面板/手机|手机弹出：笔刷尺寸|手机弹出：笔刷尺寸,笔刷尺寸手机弹出面板,phonebubblebrushsizepalette,brush,palette,bubble
phonebubbletooldetailpalette|advancedcommand|弹出式面板/手机|手机弹出：工具高级选项|手机弹出：工具高级选项,工具高级选项手机弹出面板,phonebubbletooldetailpalette,tool,palette,bubble
phonebubblecolorcirclepalette|advancedcommand|弹出式面板/手机|手机弹出：色轮|手机弹出：色轮,色轮手机弹出面板,phonebubblecolorcirclepalette,palette,color,bubble
phonebubblecolorsliderpalette|advancedcommand|弹出式面板/手机|手机弹出：颜色滑块|手机弹出：颜色滑块,颜色滑块手机弹出面板,phonebubblecolorsliderpalette,palette,color,bubble
phonebubblecolorsetpalette|advancedcommand|弹出式面板/手机|手机弹出：色板|手机弹出：色板,色板手机弹出面板,phonebubblecolorsetpalette,palette,color,bubble
phonebubblecolorblendpalette|advancedcommand|弹出式面板/手机|手机弹出：中间色|手机弹出：中间色,中间色手机弹出面板,phonebubblecolorblendpalette,palette,color,bubble
phonebubblecolorguidepalette|advancedcommand|弹出式面板/手机|手机弹出：近似色|手机弹出：近似色,近似色手机弹出面板,phonebubblecolorguidepalette,palette,color,bubble
phonebubblecolorhistorypalette|advancedcommand|弹出式面板/手机|手机弹出：颜色历史记录|手机弹出：颜色历史记录,颜色历史记录手机弹出面板,phonebubblecolorhistorypalette,palette,color,history,bubble
phonebubblemixpalette|advancedcommand|弹出式面板/手机|手机弹出：混色|手机弹出：混色,混色手机弹出面板,phonebubblemixpalette,palette,bubble
phonebubblelayerorderpalette|advancedcommand|弹出式面板/手机|手机弹出：图层|手机弹出：图层,图层手机弹出面板,phonebubblelayerorderpalette,layer,palette,bubble
phonebubblelayerfindpalette|advancedcommand|弹出式面板/手机|手机弹出：图层搜索|手机弹出：图层搜索,图层搜索手机弹出面板,phonebubblelayerfindpalette,layer,palette,bubble
phonebubblelayerpropertypalette|advancedcommand|弹出式面板/手机|手机弹出：图层属性|手机弹出：图层属性,图层属性手机弹出面板,phonebubblelayerpropertypalette,layer,palette,bubble
phonebubblelayercomppalette|advancedcommand|弹出式面板/手机|手机弹出：图层复合|手机弹出：图层复合,图层复合手机弹出面板,phonebubblelayercomppalette,layer,palette,bubble
phonebubblelighttablepalette|advancedcommand|弹出式面板/手机|手机弹出：透写台|手机弹出：透写台,透写台手机弹出面板,phonebubblelighttablepalette,palette,lighttable,bubble
phonebubbletimelinepalette|advancedcommand|弹出式面板/手机|手机弹出：时间轴|手机弹出：时间轴,时间轴手机弹出面板,phonebubbletimelinepalette,palette,bubble
phonebubblemultiviewpalette|advancedcommand|弹出式面板/手机|手机弹出：四面图|手机弹出：四面图,四面图手机弹出面板,phonebubblemultiviewpalette,view,palette,bubble
phonebubblenavigatorpalette|advancedcommand|弹出式面板/手机|手机弹出：导航器|手机弹出：导航器,导航器手机弹出面板,phonebubblenavigatorpalette,palette,bubble
phonebubblesubviewpalette|advancedcommand|弹出式面板/手机|手机弹出：辅助视图|手机弹出：辅助视图,辅助视图手机弹出面板,phonebubblesubviewpalette,view,palette,bubble
phonebubblehistorypalette|advancedcommand|弹出式面板/手机|手机弹出：历史记录|手机弹出：历史记录,历史记录手机弹出面板,phonebubblehistorypalette,palette,history,bubble
phonebubbleactionpalette|advancedcommand|弹出式面板/手机|手机弹出：自动动作|手机弹出：自动动作,自动动作手机弹出面板,phonebubbleactionpalette,palette,bubble
phonebubblememoryinfopalette|advancedcommand|弹出式面板/手机|手机弹出：信息|手机弹出：信息,信息手机弹出面板,phonebubblememoryinfopalette,palette,bubble
phonebubbleitembankpalette|advancedcommand|弹出式面板/手机|手机弹出：道具库|手机弹出：道具库,道具库手机弹出面板,phonebubbleitembankpalette,palette,bubble
phonebubblealigndistributepalette|advancedcommand|弹出式面板/手机|手机弹出：对齐·分布|手机弹出：对齐·分布,对齐·分布手机弹出面板,phonebubblealigndistributepalette,palette,bubble
phonebubblematerialpalette1|advancedcommand|弹出式面板/手机|手机弹出：素材 1|手机弹出：素材 1,phonebubblematerialpalette1,palette,bubble
phonebubblematerialpalette2|advancedcommand|弹出式面板/手机|手机弹出：素材 2|手机弹出：素材 2,phonebubblematerialpalette2,palette,bubble
phonebubblematerialpalette3|advancedcommand|弹出式面板/手机|手机弹出：素材 3|手机弹出：素材 3,phonebubblematerialpalette3,palette,bubble
phonebubblematerialpalette4|advancedcommand|弹出式面板/手机|手机弹出：素材 4|手机弹出：素材 4,phonebubblematerialpalette4,palette,bubble
phonebubblematerialpalette5|advancedcommand|弹出式面板/手机|手机弹出：素材 5|手机弹出：素材 5,phonebubblematerialpalette5,palette,bubble
phonebubblematerialpalette6|advancedcommand|弹出式面板/手机|手机弹出：素材 6|手机弹出：素材 6,phonebubblematerialpalette6,palette,bubble
phonebubblematerialpalette7|advancedcommand|弹出式面板/手机|手机弹出：素材 7|手机弹出：素材 7,phonebubblematerialpalette7,palette,bubble
phonebubblematerialpalette8|advancedcommand|弹出式面板/手机|手机弹出：素材 8|手机弹出：素材 8,phonebubblematerialpalette8,palette,bubble
phonebubblematerialpalette9|advancedcommand|弹出式面板/手机|手机弹出：素材 9|手机弹出：素材 9,phonebubblematerialpalette9,palette,bubble
phonebubblematerialpalette10|advancedcommand|弹出式面板/手机|手机弹出：素材 10|手机弹出：素材 10,phonebubblematerialpalette10,palette,bubble
phonebubblematerialpalette11|advancedcommand|弹出式面板/手机|手机弹出：素材 11|手机弹出：素材 11,phonebubblematerialpalette11,palette,bubble
phonebubblematerialpalette12|advancedcommand|弹出式面板/手机|手机弹出：素材 12|手机弹出：素材 12,phonebubblematerialpalette12,palette,bubble
phonebubblematerialpalette13|advancedcommand|弹出式面板/手机|手机弹出：素材 13|手机弹出：素材 13,phonebubblematerialpalette13,palette,bubble
phonebubblematerialpalette14|advancedcommand|弹出式面板/手机|手机弹出：素材 14|手机弹出：素材 14,phonebubblematerialpalette14,palette,bubble
phonebubblematerialpalette15|advancedcommand|弹出式面板/手机|手机弹出：素材 15|手机弹出：素材 15,phonebubblematerialpalette15,palette,bubble
canvasscrollleft|advancedcommand|选项/画布/视图|向左滚动画布|向左滚动画布,canvasscrollleft,canvas
canvasscrollright|advancedcommand|选项/画布/视图|向右滚动画布|向右滚动画布,canvasscrollright,canvas
canvasscrollup|advancedcommand|选项/画布/视图|向上滚动画布|向上滚动画布,canvasscrollup,canvas
canvasscrolldown|advancedcommand|选项/画布/视图|向下滚动画布|向下滚动画布,canvasscrolldown,canvas
canvasrulermoveleft|advancedcommand|选项/画布/尺规|向左移动尺规|向左移动尺规,canvasrulermoveleft,canvas
canvasrulermoveright|advancedcommand|选项/画布/尺规|向右移动尺规|向右移动尺规,canvasrulermoveright,canvas
canvasrulermoveup|advancedcommand|选项/画布/尺规|向上移动尺规|向上移动尺规,canvasrulermoveup,canvas
canvasrulermovedown|advancedcommand|选项/画布/尺规|向下移动尺规|向下移动尺规,canvasrulermovedown,canvas
canvasrulerrotateclockwise|advancedcommand|选项/画布/尺规|顺时针旋转尺规|顺时针旋转尺规,canvasrulerrotateclockwise,canvas,rotate,lock
canvasrulerrotatecounterclockwise|advancedcommand|选项/画布/尺规|逆时针旋转尺规|逆时针旋转尺规,canvasrulerrotatecounterclockwise,canvas,rotate,lock
canvasrulerexpand|advancedcommand|选项/画布/尺规|放大尺规|放大尺规,canvasrulerexpand,canvas
canvasrulershrink|advancedcommand|选项/画布/尺规|缩小尺规|缩小尺规,canvasrulershrink,canvas
canvasrulersetrotatecenter|advancedcommand|选项/画布/尺规|将尺规旋转中心移至窗口中央|将尺规旋转中心移至窗口中央,canvasrulersetrotatecenter,canvas,rotate
canvasvanishtogglesnap1|advancedcommand|选项/画布/透视尺|切换第一消失点吸附|切换第一消失点吸附,canvasvanishtogglesnap1,canvas
canvasvanishtogglesnap2|advancedcommand|选项/画布/透视尺|切换第二消失点吸附|切换第二消失点吸附,canvasvanishtogglesnap2,canvas
canvasvanishtogglesnap3|advancedcommand|选项/画布/透视尺|切换第三消失点吸附|切换第三消失点吸附,canvasvanishtogglesnap3,canvas
canvasvanishtogglesnapall|advancedcommand|选项/画布/透视尺|切换全部消失点吸附|切换全部消失点吸附,canvasvanishtogglesnapall,canvas
canvasvanishexclusivesnap1|advancedcommand|选项/画布/透视尺|仅吸附第一消失点|仅吸附第一消失点,canvasvanishexclusivesnap1,canvas
canvasvanishexclusivesnap2|advancedcommand|选项/画布/透视尺|仅吸附第二消失点|仅吸附第二消失点,canvasvanishexclusivesnap2,canvas
canvasvanishexclusivesnap3|advancedcommand|选项/画布/透视尺|仅吸附第三消失点|仅吸附第三消失点,canvasvanishexclusivesnap3,canvas
canvaschangefixeyelevel|advancedcommand|选项/画布/透视尺|固定视平线|固定视平线,canvaschangefixeyelevel,canvas
canvasseteyelevelhorizontal|advancedcommand|选项/画布/透视尺|水平化视平线|水平化视平线,canvasseteyelevelhorizontal,canvas
toolsizeminus|advancedcommand|选项/工具属性/画笔尺寸|减小画笔尺寸|减小画笔尺寸,toolsizeminus,tool
toolsizeplus|advancedcommand|选项/工具属性/画笔尺寸|增大画笔尺寸|增大画笔尺寸,toolsizeplus,tool
toolpressuretosize|advancedcommand|选项/工具属性/画笔尺寸|切换画笔尺寸的笔压感应|切换画笔尺寸的笔压感应,toolpressuretosize,tool
tooltilttosize|advancedcommand|选项/工具属性/画笔尺寸|切换画笔尺寸的倾斜感应|切换画笔尺寸的倾斜感应,tooltilttosize,tool
toolsizesyncviewscale|advancedcommand|选项/工具属性/画笔尺寸|画笔尺寸随视图缩放同步|画笔尺寸随视图缩放同步,toolsizesyncviewscale,view,tool
toolopacityminus|advancedcommand|选项/工具属性/不透明度|减小不透明度|减小不透明度,toolopacityminus,tool
toolopacityplus|advancedcommand|选项/工具属性/不透明度|增大不透明度|增大不透明度,toolopacityplus,tool
toolopacity10|advancedcommand|选项/工具属性/不透明度|将不透明度设为 10%|将不透明度设为 10%,toolopacity10,tool
toolopacity20|advancedcommand|选项/工具属性/不透明度|将不透明度设为 20%|将不透明度设为 20%,toolopacity20,tool
toolopacity30|advancedcommand|选项/工具属性/不透明度|将不透明度设为 30%|将不透明度设为 30%,toolopacity30,tool
toolopacity40|advancedcommand|选项/工具属性/不透明度|将不透明度设为 40%|将不透明度设为 40%,toolopacity40,tool
toolopacity50|advancedcommand|选项/工具属性/不透明度|将不透明度设为 50%|将不透明度设为 50%,toolopacity50,tool
toolopacity60|advancedcommand|选项/工具属性/不透明度|将不透明度设为 60%|将不透明度设为 60%,toolopacity60,tool
toolopacity70|advancedcommand|选项/工具属性/不透明度|将不透明度设为 70%|将不透明度设为 70%,toolopacity70,tool
toolopacity80|advancedcommand|选项/工具属性/不透明度|将不透明度设为 80%|将不透明度设为 80%,toolopacity80,tool
toolopacity90|advancedcommand|选项/工具属性/不透明度|将不透明度设为 90%|将不透明度设为 90%,toolopacity90,tool
toolopacity100|advancedcommand|选项/工具属性/不透明度|将不透明度设为 100%|将不透明度设为 100%,toolopacity100,tool
toolpressuretoopacity|advancedcommand|选项/工具属性/不透明度|切换不透明度的笔压感应|切换不透明度的笔压感应,toolpressuretoopacity,tool
toolcompositeblend|advancedcommand|选项/工具属性/混合模式|设为混合模式：正常|设为混合模式：正常,混合模式正常,toolcompositeblend,tool
toolcompositedarken|advancedcommand|选项/工具属性/混合模式|设为混合模式：变暗|设为混合模式：变暗,混合模式变暗,toolcompositedarken,tool
toolcompositemultiply|advancedcommand|选项/工具属性/混合模式|设为混合模式：正片叠底|设为混合模式：正片叠底,混合模式正片叠底,toolcompositemultiply,tool
toolcompositeburncolor|advancedcommand|选项/工具属性/混合模式|设为混合模式：颜色加深|设为混合模式：颜色加深,混合模式颜色加深,toolcompositeburncolor,tool,color
toolcompositeburnlinear|advancedcommand|选项/工具属性/混合模式|设为混合模式：线性加深|设为混合模式：线性加深,混合模式线性加深,toolcompositeburnlinear,tool
toolcompositeburnblack|advancedcommand|选项/工具属性/混合模式|设为混合模式：深色|设为混合模式：深色,混合模式深色,toolcompositeburnblack,tool
toolcompositesubtract|advancedcommand|选项/工具属性/混合模式|设为混合模式：减去|设为混合模式：减去,混合模式减去,toolcompositesubtract,tool
toolcompositelighten|advancedcommand|选项/工具属性/混合模式|设为混合模式：变亮|设为混合模式：变亮,混合模式变亮,toolcompositelighten,tool
toolcompositescreen|advancedcommand|选项/工具属性/混合模式|设为混合模式：滤色|设为混合模式：滤色,混合模式滤色,toolcompositescreen,tool
toolcompositedodgecolor|advancedcommand|选项/工具属性/混合模式|设为混合模式：颜色减淡|设为混合模式：颜色减淡,混合模式颜色减淡,toolcompositedodgecolor,tool,color
toolcompositedodgecolorglow|advancedcommand|选项/工具属性/混合模式|设为混合模式：发光减淡|设为混合模式：发光减淡,混合模式发光减淡,toolcompositedodgecolorglow,tool,color
toolcompositedodgewhite|advancedcommand|选项/工具属性/混合模式|设为混合模式：白色减淡|设为混合模式：白色减淡,混合模式白色减淡,toolcompositedodgewhite,tool
toolcompositeadd|advancedcommand|选项/工具属性/混合模式|设为混合模式：添加|设为混合模式：添加,混合模式添加,toolcompositeadd,tool
toolcompositeaddglow|advancedcommand|选项/工具属性/混合模式|设为混合模式：添加发光|设为混合模式：添加发光,混合模式添加发光,toolcompositeaddglow,tool
toolcompositeoverlay|advancedcommand|选项/工具属性/混合模式|设为混合模式：叠加|设为混合模式：叠加,混合模式叠加,toolcompositeoverlay,tool
toolcompositesoftlight|advancedcommand|选项/工具属性/混合模式|设为混合模式：柔光|设为混合模式：柔光,混合模式柔光,toolcompositesoftlight,tool
toolcompositehardlight|advancedcommand|选项/工具属性/混合模式|设为混合模式：强光|设为混合模式：强光,混合模式强光,toolcompositehardlight,tool
toolcompositedifference|advancedcommand|选项/工具属性/混合模式|设为混合模式：差值|设为混合模式：差值,混合模式差值,toolcompositedifference,tool
toolcompositeerase|advancedcommand|选项/工具属性/混合模式|设为混合模式：擦除|设为混合模式：擦除,混合模式擦除,toolcompositeerase,tool
toolcompositebackground|advancedcommand|选项/工具属性/混合模式|设为混合模式：背景|设为混合模式：背景,混合模式背景,toolcompositebackground,tool
toolcompositereplacealpha|advancedcommand|选项/工具属性/混合模式|设为混合模式：替换透明度|设为混合模式：替换透明度,混合模式替换透明度,toolcompositereplacealpha,tool
toolcompositecomparealpha|advancedcommand|选项/工具属性/混合模式|设为混合模式：比较透明度|设为混合模式：比较透明度,混合模式比较透明度,toolcompositecomparealpha,tool
toolcompositeerasecompare|advancedcommand|选项/工具属性/混合模式|设为混合模式：擦除比较|设为混合模式：擦除比较,混合模式擦除比较,toolcompositeerasecompare,tool
toolcompositevividlight|advancedcommand|选项/工具属性/混合模式|设为混合模式：亮光|设为混合模式：亮光,混合模式亮光,toolcompositevividlight,tool
toolcompositelinearlight|advancedcommand|选项/工具属性/混合模式|设为混合模式：线性光|设为混合模式：线性光,混合模式线性光,toolcompositelinearlight,tool
toolcompositepinlight|advancedcommand|选项/工具属性/混合模式|设为混合模式：点光|设为混合模式：点光,混合模式点光,toolcompositepinlight,tool
toolcompositehardmix|advancedcommand|选项/工具属性/混合模式|设为混合模式：硬混合|设为混合模式：硬混合,混合模式硬混合,toolcompositehardmix,tool
toolcompositeexclusion|advancedcommand|选项/工具属性/混合模式|设为混合模式：排除|设为混合模式：排除,混合模式排除,toolcompositeexclusion,tool
toolcompositedarkencolor|advancedcommand|选项/工具属性/混合模式|设为混合模式：变暗颜色|设为混合模式：变暗颜色,混合模式变暗颜色,toolcompositedarkencolor,tool,color
toolcompositelightencolor|advancedcommand|选项/工具属性/混合模式|设为混合模式：变亮颜色|设为混合模式：变亮颜色,混合模式变亮颜色,toolcompositelightencolor,tool,color
toolcompositedivide|advancedcommand|选项/工具属性/混合模式|设为混合模式：划分|设为混合模式：划分,混合模式划分,toolcompositedivide,tool
toolcompositehue|advancedcommand|选项/工具属性/混合模式|设为混合模式：色相|设为混合模式：色相,混合模式色相,toolcompositehue,tool
toolcompositesaturation|advancedcommand|选项/工具属性/混合模式|设为混合模式：饱和度|设为混合模式：饱和度,混合模式饱和度,toolcompositesaturation,tool
toolcompositecolor|advancedcommand|选项/工具属性/混合模式|设为混合模式：颜色|设为混合模式：颜色,混合模式颜色,toolcompositecolor,tool,color
toolcompositebrightness|advancedcommand|选项/工具属性/混合模式|设为混合模式：明度|设为混合模式：明度,混合模式明度,toolcompositebrightness,tool
toolbrushusewatercolor|advancedcommand|选项/工具属性/混色|切换混色|切换混色,toolbrushusewatercolor,tool,brush,color
toolbrushmixcolorminus|advancedcommand|选项/工具属性/混色|减少颜料量|减少颜料量,toolbrushmixcolorminus,tool,brush,color
toolbrushmixcolorplus|advancedcommand|选项/工具属性/混色|增加颜料量|增加颜料量,toolbrushmixcolorplus,tool,brush,color
toolbrushmixalphaminus|advancedcommand|选项/工具属性/混色|减少颜料浓度|减少颜料浓度,toolbrushmixalphaminus,tool,brush
toolbrushmixalphaplus|advancedcommand|选项/工具属性/混色|增加颜料浓度|增加颜料浓度,toolbrushmixalphaplus,tool,brush
toolbrushmixcolorextensionminus|advancedcommand|选项/工具属性/混色|减少颜色延展|减少颜色延展,toolbrushmixcolorextensionminus,tool,brush,color
toolbrushmixcolorextensionplus|advancedcommand|选项/工具属性/混色|增加颜色延展|增加颜色延展,toolbrushmixcolorextensionplus,tool,brush,color
toolchangepatterncolor|advancedcommand|选项/工具属性/颜色|切换图案颜色|切换图案颜色,toolchangepatterncolor,tool,color
toolchangestrokecolor|advancedcommand|选项/工具属性/颜色|切换笔画颜色|切换笔画颜色,toolchangestrokecolor,tool,color
toolantialiasno|advancedcommand|选项/工具属性/抗锯齿|设置抗锯齿为无|设置抗锯齿为无,toolantialiasno,tool
toolantialiasweak|advancedcommand|选项/工具属性/抗锯齿|设置抗锯齿为弱|设置抗锯齿为弱,toolantialiasweak,tool
toolantialiasmiddle|advancedcommand|选项/工具属性/抗锯齿|设置抗锯齿为中|设置抗锯齿为中,toolantialiasmiddle,tool
toolantialiasstrong|advancedcommand|选项/工具属性/抗锯齿|设置抗锯齿为强|设置抗锯齿为强,toolantialiasstrong,tool
toolfillantialias|advancedcommand|选项/工具属性/抗锯齿|切换填充抗锯齿|切换填充抗锯齿,toolfillantialias,tool
toolbrushhardnessminus|advancedcommand|选项/工具属性/画笔|降低硬度|降低硬度,toolbrushhardnessminus,tool,brush
toolbrushhardnessplus|advancedcommand|选项/工具属性/画笔|提高硬度|提高硬度,toolbrushhardnessplus,tool,brush
toolbrushflowminus|advancedcommand|选项/工具属性/画笔|降低笔刷浓度|降低笔刷浓度,toolbrushflowminus,tool,brush
toolbrushflowplus|advancedcommand|选项/工具属性/画笔|提高笔刷浓度|提高笔刷浓度,toolbrushflowplus,tool,brush
toolbrushflow10|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 10%|将笔刷浓度设为 10%,toolbrushflow10,tool,brush
toolbrushflow20|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 20%|将笔刷浓度设为 20%,toolbrushflow20,tool,brush
toolbrushflow30|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 30%|将笔刷浓度设为 30%,toolbrushflow30,tool,brush
toolbrushflow40|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 40%|将笔刷浓度设为 40%,toolbrushflow40,tool,brush
toolbrushflow50|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 50%|将笔刷浓度设为 50%,toolbrushflow50,tool,brush
toolbrushflow60|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 60%|将笔刷浓度设为 60%,toolbrushflow60,tool,brush
toolbrushflow70|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 70%|将笔刷浓度设为 70%,toolbrushflow70,tool,brush
toolbrushflow80|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 80%|将笔刷浓度设为 80%,toolbrushflow80,tool,brush
toolbrushflow90|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 90%|将笔刷浓度设为 90%,toolbrushflow90,tool,brush
toolbrushflow100|advancedcommand|选项/工具属性/画笔|将笔刷浓度设为 100%|将笔刷浓度设为 100%,toolbrushflow100,tool,brush
toolpressuretoflow|advancedcommand|选项/工具属性/画笔|切换笔刷浓度的笔压感应|切换笔刷浓度的笔压感应,toolpressuretoflow,tool
toolbrushthicknessminus|advancedcommand|选项/工具属性/画笔|减少粗细|减少粗细,toolbrushthicknessminus,tool,brush
toolbrushthicknessplus|advancedcommand|选项/工具属性/画笔|增加粗细|增加粗细,toolbrushthicknessplus,tool,brush
toolbrushrotationcounterclockwise|advancedcommand|选项/工具属性/画笔|逆时针旋转笔尖|逆时针旋转笔尖,toolbrushrotationcounterclockwise,tool,brush,lock
toolbrushrotationclockwise|advancedcommand|选项/工具属性/画笔|顺时针旋转笔尖|顺时针旋转笔尖,toolbrushrotationclockwise,tool,brush,lock
toolbrushreversehorizontal|advancedcommand|选项/工具属性/画笔|水平翻转笔尖|水平翻转笔尖,toolbrushreversehorizontal,tool,brush
toolbrushreversevertical|advancedcommand|选项/工具属性/画笔|垂直翻转笔尖|垂直翻转笔尖,toolbrushreversevertical,tool,brush
toolbrushspray|advancedcommand|选项/工具属性/喷雾|切换喷雾|切换喷雾,toolbrushspray,tool,brush
toolbrushspraysizeminus|advancedcommand|选项/工具属性/喷雾|减小粒子尺寸|减小粒子尺寸,toolbrushspraysizeminus,tool,brush
toolbrushspraysizeplus|advancedcommand|选项/工具属性/喷雾|增大粒子尺寸|增大粒子尺寸,toolbrushspraysizeplus,tool,brush
toolbrushspraydensityminus|advancedcommand|选项/工具属性/喷雾|降低粒子密度|降低粒子密度,toolbrushspraydensityminus,tool,brush
toolbrushspraydebsityplus|advancedcommand|选项/工具属性/喷雾|提高粒子密度|提高粒子密度,toolbrushspraydebsityplus,tool,brush
toolbrushintervalminus|advancedcommand|选项/工具属性/喷雾|缩短笔刷间隔|缩短笔刷间隔,toolbrushintervalminus,tool,brush
toolbrushintervalplus|advancedcommand|选项/工具属性/喷雾|延长笔刷间隔|延长笔刷间隔,toolbrushintervalplus,tool,brush
toolbrushcontinuousplot|advancedcommand|选项/工具属性/喷雾|切换连续描画|切换连续描画,toolbrushcontinuousplot,tool,brush
tooldualsizeminus|advancedcommand|选项/工具属性/双画笔|减小副画笔尺寸|减小副画笔尺寸,tooldualsizeminus,tool
tooldualsizeplus|advancedcommand|选项/工具属性/双画笔|增大副画笔尺寸|增大副画笔尺寸,tooldualsizeplus,tool
toolpressuretodualsize|advancedcommand|选项/工具属性/双画笔|切换副画笔尺寸的笔压感应|切换副画笔尺寸的笔压感应,toolpressuretodualsize,tool
tooldualhardnessminus|advancedcommand|选项/工具属性/双画笔|降低副画笔硬度|降低副画笔硬度,tooldualhardnessminus,tool
tooldualhardnessplus|advancedcommand|选项/工具属性/双画笔|提高副画笔硬度|提高副画笔硬度,tooldualhardnessplus,tool
tooldualflowminus|advancedcommand|选项/工具属性/双画笔|降低副画笔浓度|降低副画笔浓度,tooldualflowminus,tool
tooldualflowplus|advancedcommand|选项/工具属性/双画笔|提高副画笔浓度|提高副画笔浓度,tooldualflowplus,tool
toolpressuretodualflow|advancedcommand|选项/工具属性/双画笔|切换副画笔浓度的笔压感应|切换副画笔浓度的笔压感应,toolpressuretodualflow,tool
tooldualspraysizeminus|advancedcommand|选项/工具属性/双画笔|减小副画笔粒子尺寸|减小副画笔粒子尺寸,tooldualspraysizeminus,tool
tooldualspraysizeplus|advancedcommand|选项/工具属性/双画笔|增大副画笔粒子尺寸|增大副画笔粒子尺寸,tooldualspraysizeplus,tool
tooldualspraydensityminus|advancedcommand|选项/工具属性/双画笔|降低副画笔粒子密度|降低副画笔粒子密度,tooldualspraydensityminus,tool
tooldualspraydensityplus|advancedcommand|选项/工具属性/双画笔|提高副画笔粒子密度|提高副画笔粒子密度,tooldualspraydensityplus,tool
toolbrushusewateredge|advancedcommand|选项/工具属性/水彩边缘|切换水彩边缘|切换水彩边缘,toolbrushusewateredge,tool,brush
toolbrushusevectoreraser|advancedcommand|选项/工具属性/矢量擦除|切换矢量擦除|切换矢量擦除,toolbrushusevectoreraser,tool,brush
toolbrushvectoreraserpart|advancedcommand|选项/工具属性/矢量擦除|矢量擦除方式：接触部分|矢量擦除方式：接触部分,toolbrushvectoreraserpart,tool,brush
toolbrushvectorerasertrim|advancedcommand|选项/工具属性/矢量擦除|矢量擦除方式：至交点|矢量擦除方式：至交点,toolbrushvectorerasertrim,tool,brush
toolbrushvectoreraserwhole|advancedcommand|选项/工具属性/矢量擦除|矢量擦除方式：整条线|矢量擦除方式：整条线,toolbrushvectoreraserwhole,tool,brush
toolbrushvectoreraserreferalllayer|advancedcommand|选项/工具属性/矢量擦除|切换矢量擦除参照所有图层|切换矢量擦除参照所有图层,toolbrushvectoreraserreferalllayer,layer,tool,brush
toolbrusherasealllayer|advancedcommand|选项/工具属性/矢量擦除|切换擦除所有图层|切换擦除所有图层,toolbrusherasealllayer,layer,tool,brush
toolbrushsharpencorner|advancedcommand|选项/工具属性/画笔|锐化拐角|锐化拐角,toolbrushsharpencorner,tool,brush
toolflickerreductionminus|advancedcommand|选项/工具属性/抖动修正|降低抖动修正|降低抖动修正,toolflickerreductionminus,tool
toolflickerreductionplus|advancedcommand|选项/工具属性/抖动修正|提高抖动修正|提高抖动修正,toolflickerreductionplus,tool
toolflickerreductionbyspeed|advancedcommand|选项/工具属性/抖动修正|按速度调整抖动修正|按速度调整抖动修正,toolflickerreductionbyspeed,tool
toolbrushuserevision|advancedcommand|选项/工具属性/笔迹修正|切换笔迹修正|切换笔迹修正,toolbrushuserevision,tool,brush
toolbrushrevisionminus|advancedcommand|选项/工具属性/笔迹修正|减少笔迹修正|减少笔迹修正,toolbrushrevisionminus,tool,brush
toolbrushrevisionplus|advancedcommand|选项/工具属性/笔迹修正|增加笔迹修正|增加笔迹修正,toolbrushrevisionplus,tool,brush
toolbrushenablesnap|advancedcommand|选项/工具属性/画笔|启用笔刷吸附|启用笔刷吸附,toolbrushenablesnap,tool,brush
toolbrushusevectormagnet|advancedcommand|选项/工具属性/矢量磁铁|切换矢量磁铁|切换矢量磁铁,toolbrushusevectormagnet,tool,brush
toolbrushvectormagnetminus|advancedcommand|选项/工具属性/矢量磁铁|降低矢量磁铁吸附力|降低矢量磁铁吸附力,toolbrushvectormagnetminus,tool,brush
toolbrushvectormagnetplus|advancedcommand|选项/工具属性/矢量磁铁|提高矢量磁铁吸附力|提高矢量磁铁吸附力,toolbrushvectormagnetplus,tool,brush
toolinouttosize|advancedcommand|选项/工具属性/笔画起止|切换画笔尺寸的开始与结束|切换画笔尺寸的开始与结束,toolinouttosize,tool
toolinouttoflow|advancedcommand|选项/工具属性/笔画起止|切换画笔浓度的开始与结束|切换画笔浓度的开始与结束,toolinouttoflow,tool
toolusein|advancedcommand|选项/工具属性/笔画起止|启用开始|启用开始,toolusein,tool
tooluseout|advancedcommand|选项/工具属性/笔画起止|启用结束|启用结束,tooluseout,tool
toolbrushusereferlayer|advancedcommand|选项/工具属性/参照|切换参照其他图层|切换参照其他图层,toolbrushusereferlayer,layer,tool,brush
toolselectcreatenew|advancedcommand|选项/工具属性/选区|选择模式：新建选区|选择模式：新建选区,toolselectcreatenew,new,select,tool
toolselectcreateadd|advancedcommand|选项/工具属性/选区|选择模式：添加到选区|选择模式：添加到选区,toolselectcreateadd,select,tool
toolselectcreatesubtract|advancedcommand|选项/工具属性/选区|选择模式：从选区减去|选择模式：从选区减去,toolselectcreatesubtract,select,tool
toolselectcreatemultiply|advancedcommand|选项/工具属性/选区|选择模式：与选区交叉|选择模式：与选区交叉,toolselectcreatemultiply,select,tool
toolfillcontinuouspixel|advancedcommand|选项/工具属性/填充|切换仅连续像素|切换仅连续像素,toolfillcontinuouspixel,tool
toolfilluseclosegap|advancedcommand|选项/工具属性/填充|切换闭合间隙|切换闭合间隙,toolfilluseclosegap,close,tool
toolfillclosegapminus|advancedcommand|选项/工具属性/填充|缩小闭合间隙|缩小闭合间隙,toolfillclosegapminus,close,tool
toolfillclosegapplus|advancedcommand|选项/工具属性/填充|扩大闭合间隙|扩大闭合间隙,toolfillclosegapplus,close,tool
toolfillcolormarginminus|advancedcommand|选项/工具属性/填充|减小颜色容差|减小颜色容差,toolfillcolormarginminus,tool,color
toolfillcolormarginplus|advancedcommand|选项/工具属性/填充|增大颜色容差|增大颜色容差,toolfillcolormarginplus,tool,color
toolfilluseexpand|advancedcommand|选项/工具属性/填充|切换扩展区域|切换扩展区域,toolfilluseexpand,tool
toolfixedshapeuseaspect|advancedcommand|选项/工具属性/图形|切换固定长宽比|切换固定长宽比,toolfixedshapeuseaspect,tool
toolshapestartcenter|advancedcommand|选项/工具属性/图形|切换从中心开始绘制|切换从中心开始绘制,toolshapestartcenter,tool
toolrotateshape|advancedcommand|选项/工具属性/图形|切换固定后旋转|切换固定后旋转,toolrotateshape,tool,rotate
toolrefermultilayer|advancedcommand|选项/工具属性/参照|切换多图层参照|切换多图层参照,toolrefermultilayer,layer,tool
toolreferlayertypealllayer|advancedcommand|选项/工具属性/参照|参照类型：所有图层|参照类型：所有图层,toolreferlayertypealllayer,layer,tool
toolreferlayertypereferlayer|advancedcommand|选项/工具属性/参照|参照类型：参照图层|参照类型：参照图层,toolreferlayertypereferlayer,layer,tool
toolreferlayertypeselectedlayer|advancedcommand|选项/工具属性/参照|参照类型：所选图层|参照类型：所选图层,toolreferlayertypeselectedlayer,layer,select,tool
toolreferlayertypelayerinfolder|advancedcommand|选项/工具属性/参照|参照类型：图层文件夹|参照类型：图层文件夹,toolreferlayertypelayerinfolder,layer,tool,folder
toolfillnotreferdraft|advancedcommand|选项/工具属性/参照|不参照草稿图层|不参照草稿图层,toolfillnotreferdraft,tool
toolfillnotrefertext|advancedcommand|选项/工具属性/参照|不参照文本图层|不参照文本图层,toolfillnotrefertext,tool
toolfillnotreferballoon|advancedcommand|选项/工具属性/参照|不参照对白框图层|不参照对白框图层,toolfillnotreferballoon,tool
toolfillnotrefercurrent|advancedcommand|选项/工具属性/参照|不参照当前图层|不参照当前图层,toolfillnotrefercurrent,tool
toolfillnotreferpaper|advancedcommand|选项/工具属性/参照|不参照纸张图层|不参照纸张图层,toolfillnotreferpaper,tool
toolfillnotreferlocked|advancedcommand|选项/工具属性/参照|不参照锁定图层|不参照锁定图层,toolfillnotreferlocked,tool,lock
toolfillrefervectorcenter|advancedcommand|选项/工具属性/参照|参照矢量中心线|参照矢量中心线,toolfillrefervectorcenter,tool
toolfillspuitrefertypecurrent|advancedcommand|选项/工具属性/吸管|吸管参照：当前图层|吸管参照：当前图层,toolfillspuitrefertypecurrent,tool
toolfillspuitrefertypetop|advancedcommand|选项/工具属性/吸管|吸管参照：上层图层|吸管参照：上层图层,toolfillspuitrefertypetop,tool
toolfillspuitrefertyperendered|advancedcommand|选项/工具属性/吸管|吸管参照：显示图层|吸管参照：显示图层,toolfillspuitrefertyperendered,tool
toolfillspuitnotreferdraft|advancedcommand|选项/工具属性/吸管|吸管不参照草稿图层|吸管不参照草稿图层,toolfillspuitnotreferdraft,tool
toolfillspuitnotrefertext|advancedcommand|选项/工具属性/吸管|吸管不参照文本图层|吸管不参照文本图层,toolfillspuitnotrefertext,tool
toolfillspuitnotreferballoon|advancedcommand|选项/工具属性/吸管|吸管不参照对白框图层|吸管不参照对白框图层,toolfillspuitnotreferballoon,tool
toolfillspuitnotreferpaper|advancedcommand|选项/工具属性/吸管|吸管不参照纸张图层|吸管不参照纸张图层,toolfillspuitnotreferpaper,tool
toolfillspuitnotreferlocked|advancedcommand|选项/工具属性/吸管|吸管不参照锁定图层|吸管不参照锁定图层,toolfillspuitnotreferlocked,tool,lock
toolselectlayernotselectdraft|advancedcommand|选项/工具属性/图层选择|选择图层时不选草稿图层|选择图层时不选草稿图层,toolselectlayernotselectdraft,layer,select,tool
toolselectlayernotselecttext|advancedcommand|选项/工具属性/图层选择|选择图层时不选文本图层|选择图层时不选文本图层,toolselectlayernotselecttext,layer,select,tool
toolselectlayernotselectballoon|advancedcommand|选项/工具属性/图层选择|选择图层时不选对白框图层|选择图层时不选对白框图层,toolselectlayernotselectballoon,layer,select,tool
toolselectlayernotselectlocked|advancedcommand|选项/工具属性/图层选择|选择图层时不选锁定图层|选择图层时不选锁定图层,toolselectlayernotselectlocked,layer,select,tool,lock
toolselectlayernotselectmonochromefill|advancedcommand|选项/工具属性/图层选择|选择图层时不选单色填充图层|选择图层时不选单色填充图层,toolselectlayernotselectmonochromefill,layer,select,tool
toolobjectoperationatblankselectlayer|advancedcommand|选项/工具属性/对象|在空白处操作时选择图层|在空白处操作时选择图层,toolobjectoperationatblankselectlayer,layer,select,tool
toolobjectoperationatblankselectbydrag|advancedcommand|选项/工具属性/对象|在空白处操作时框选图层|在空白处操作时框选图层,toolobjectoperationatblankselectbydrag,select,tool
toolobjectselectfolder|advancedcommand|选项/工具属性/对象|对象操作：选择图层文件夹|对象操作：选择图层文件夹,toolobjectselectfolder,select,tool,folder
toolobject3dmanipulatorvisiblemoveonly|advancedcommand|选项/工具属性/3D 操纵器|仅显示移动操纵器|仅显示移动操纵器,toolobject3dmanipulatorvisiblemoveonly,tool
toolobject3dmanipulatorvisiblerotateonly|advancedcommand|选项/工具属性/3D 操纵器|仅显示旋转操纵器|仅显示旋转操纵器,toolobject3dmanipulatorvisiblerotateonly,tool,rotate
toolobject3dmanipulatorvisiblescaleonly|advancedcommand|选项/工具属性/3D 操纵器|仅显示缩放操纵器|仅显示缩放操纵器,toolobject3dmanipulatorvisiblescaleonly,tool
toolobject3dmanipulatorvisibleall|advancedcommand|选项/工具属性/3D 操纵器|显示全部操纵器|显示全部操纵器,toolobject3dmanipulatorvisibleall,tool
toolvectorpointmoveoperation|advancedcommand|选项/工具属性/矢量控制点|移动控制点|移动控制点,toolvectorpointmoveoperation,tool
toolvectorpointaddoperation|advancedcommand|选项/工具属性/矢量控制点|添加控制点|添加控制点,toolvectorpointaddoperation,tool
toolvectorpointdeleteoperation|advancedcommand|选项/工具属性/矢量控制点|删除控制点|删除控制点,toolvectorpointdeleteoperation,tool,delete
toolvectorpointchangecorneroperation|advancedcommand|选项/工具属性/矢量控制点|切换控制点转角|切换控制点转角,toolvectorpointchangecorneroperation,tool
toolvectorpointwidthoperation|advancedcommand|选项/工具属性/矢量控制点|调整控制点线宽|调整控制点线宽,toolvectorpointwidthoperation,tool
toolvectorpointdensityoperation|advancedcommand|选项/工具属性/矢量控制点|调整控制点密度|调整控制点密度,toolvectorpointdensityoperation,tool
toolvectorpointdivideoperation|advancedcommand|选项/工具属性/矢量控制点|分割控制点|分割控制点,toolvectorpointdivideoperation,tool
toolvectorpinchlevelminus|advancedcommand|选项/工具属性/捏合线|降低捏合级别|降低捏合级别,toolvectorpinchlevelminus,tool
toolvectorpinchlevelplus|advancedcommand|选项/工具属性/捏合线|提高捏合级别|提高捏合级别,toolvectorpinchlevelplus,tool
toolvectorpinchareaminus|advancedcommand|选项/工具属性/捏合线|缩小效果范围|缩小效果范围,toolvectorpinchareaminus,tool
toolvectorpinchareaplus|advancedcommand|选项/工具属性/捏合线|扩大效果范围|扩大效果范围,toolvectorpinchareaplus,tool
toolsizeprevious|advancedcommand|选项/笔刷尺寸|选择较小的画笔尺寸预设|选择较小的画笔尺寸预设,toolsizeprevious,tool
toolsizenext|advancedcommand|选项/笔刷尺寸|选择较大的画笔尺寸预设|选择较大的画笔尺寸预设,toolsizenext,tool
subtoolprevioussubtool|advancedcommand|选项/子工具|切换到上一子工具|切换到上一子工具,subtoolprevioussubtool,tool,subtool
subtoolnextsubtool|advancedcommand|选项/子工具|切换到下一子工具|切换到下一子工具,subtoolnextsubtool,tool,subtool
subtoolpreviousgroup|advancedcommand|选项/子工具|切换到上一子工具组|切换到上一子工具组,subtoolpreviousgroup,tool,subtool
subtoolnextgroup|advancedcommand|选项/子工具|切换到下一子工具组|切换到下一子工具组,subtoolnextgroup,tool,subtool
subtoolpreviouscurrent|advancedcommand|选项/子工具|切换到上次使用的子工具|切换到上次使用的子工具,subtoolpreviouscurrent,tool,subtool
subtoollock|advancedcommand|选项/子工具|锁定子工具|锁定子工具,subtoollock,tool,subtool,lock
subtoolreset|advancedcommand|选项/子工具|重置为默认值|重置为默认值,subtoolreset,tool,subtool,reset
subtoolsettoinitial|advancedcommand|选项/子工具|设为默认值|设为默认值,subtoolsettoinitial,tool,subtool
layerfolderopencloseselected|advancedcommand|选项/图层/文件夹开关|打开/关闭所选图层组|打开/关闭所选图层组,layerfolderopencloseselected,open,close,layer,select,folder
layerfolderopencloseselectedwithdescendant|advancedcommand|选项/图层/文件夹开关|打开/关闭所选图层组及子级|打开/关闭所选图层组及子级,layerfolderopencloseselectedwithdescendant,open,close,layer,select,folder
layerfolderopencloseselectedwithsibling|advancedcommand|选项/图层/文件夹开关|打开/关闭所选图层组及同级|打开/关闭所选图层组及同级,layerfolderopencloseselectedwithsibling,open,close,layer,select,folder
layerfolderopencloseselectedwithsiblingdescendant|advancedcommand|选项/图层/文件夹开关|打开/关闭所选图层组及同级和子级|打开/关闭所选图层组及同级和子级,layerfolderopencloseselectedwithsiblingdescendant,open,close,layer,select,folder
layerfolderopencloseall|advancedcommand|选项/图层/文件夹开关|全部打开/关闭图层组|全部打开/关闭图层组,layerfolderopencloseall,open,close,layer,folder
layerpropuseedge|advancedcommand|选项/图层属性|切换边界效果|切换边界效果,layerpropuseedge,layer
layerpropuseline|advancedcommand|选项/图层属性|切换线条提取效果|切换线条提取效果,layerpropuseline,layer
layerpropusetone|advancedcommand|选项/图层属性|切换使用网点|切换使用网点,layerpropusetone,layer
layerpropusereducecolor|advancedcommand|选项/图层属性|切换使用减少颜色|切换使用减少颜色,layerpropusereducecolor,layer,color
layerpropusetexturemap|advancedcommand|选项/图层属性|切换使用纹理贴图|切换使用纹理贴图,layerpropusetexturemap,layer
layerpropuselayercolor|advancedcommand|选项/图层属性|切换使用图层颜色|切换使用图层颜色,layerpropuselayercolor,layer,color
layerpropertyregistdefault|advancedcommand|选项/图层属性|保存为默认值|保存为默认值,layerpropertyregistdefault,layer
layercompapplyprevious|advancedcommand|选项/图层复合|应用上一个图层复合|应用上一个图层复合,layercompapplyprevious,layer,apply
layercompapplynext|advancedcommand|选项/图层复合|应用下一个图层复合|应用下一个图层复合,layercompapplynext,layer,apply
layercompoverwrite|advancedcommand|选项/图层复合|覆盖当前图层复合|覆盖当前图层复合,layercompoverwrite,layer
layercompaddbyshortcut|advancedcommand|选项/图层复合|添加图层复合|添加图层复合,layercompaddbyshortcut,layer,cut
layercompdelete|advancedcommand|选项/图层复合|删除图层复合|删除图层复合,layercompdelete,layer,delete
layercompshowaddedlayer|advancedcommand|选项/图层复合|显示图层复合中新添加的图层|显示图层复合中新添加的图层,layercompshowaddedlayer,layer
quickaccesssetting|advancedcommand|选项/快速访问|快速访问设置|快速访问设置,quickaccesssetting,quickaccess
togglelighttabletoolwithchangelayer|advancedcommand|选项/动画胶片|切换透写台工具|切换透写台工具,togglelighttabletoolwithchangelayer,layer,tool,lighttable
subcanvasregistimagefromclipboard|advancedcommand|选项/辅助视图|从剪贴板注册辅助视图图像|从剪贴板注册辅助视图图像,subcanvasregistimagefromclipboard,canvas
applicationchangecurrentcolor|advancedcommand|选项/绘图色|切换当前绘图色|切换当前绘图色,applicationchangecurrentcolor,color
applicationchangecolortransparent|advancedcommand|选项/绘图色|切换绘图色和透明色|切换绘图色和透明色,applicationchangecolortransparent,color
applicationchangenextcolor|advancedcommand|选项/绘图色|切换到下一绘图色|切换到下一绘图色,applicationchangenextcolor,color
applicationchangemaincolor|advancedcommand|选项/绘图色|切换至主色|切换至主色,applicationchangemaincolor,color
applicationchangesubcolor|advancedcommand|选项/绘图色|切换至辅助色|切换至辅助色,applicationchangesubcolor,color
applicationchangetransparent|advancedcommand|选项/绘图色|切换至透明色|切换至透明色,applicationchangetransparent
applicationchangemaincolorandtransparent|advancedcommand|选项/绘图色|切换主色和透明色|切换主色和透明色,applicationchangemaincolorandtransparent,color
applicationchangesubcolorandtransparent|advancedcommand|选项/绘图色|切换辅助色和透明色|切换辅助色和透明色,applicationchangesubcolorandtransparent,color
applicationswapmainandsubcolor|advancedcommand|选项/绘图色|切换主色和辅助色|切换主色和辅助色,applicationswapmainandsubcolor,color
applicationresetmainandsubcolor|advancedcommand|选项/绘图色|主色设为黑、辅助色设为白|主色设为黑、辅助色设为白,applicationresetmainandsubcolor,color,reset
applicationopencolorsetting|advancedcommand|选项/绘图色|打开颜色设置|打开颜色设置,applicationopencolorsetting,open,color
applicationtabletandgesture|advancedcommand|选项/触摸手势|笔和触摸各自使用不同工具|笔和触摸各自使用不同工具,applicationtabletandgesture
applicationtabletonly|advancedcommand|选项/触摸手势|仅使用笔操作|仅使用笔操作,applicationtabletonly
applicationgestureonly|advancedcommand|选项/触摸手势|仅使用触摸操作|仅使用触摸操作,applicationgestureonly
applicationgestureonoff|advancedcommand|选项/触摸手势|切换触摸手势|切换触摸手势,applicationgestureonoff
applicationpengesturemodifykeysetting|advancedcommand|选项/触摸手势|设置笔和手势的修饰键|设置笔和手势的修饰键,applicationpengesturemodifykeysetting
applicationpreferencegesture|advancedcommand|选项/触摸手势|触控手势设置|触控手势设置,applicationpreferencegesture
editcutandpaste|advancedcommand|选项/编辑|剪切并粘贴|剪切并粘贴,editcutandpaste,edit,paste,cut
editcopyandpaste|advancedcommand|选项/编辑|复制并粘贴|复制并粘贴,editcopyandpaste,edit,copy,paste
e0b604b857-a941-d59d-b743-5bdf7ff707|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 e0b604b8）|未识别命令（ID前缀 e0b604b8）,未识别快捷键命令,unknown shortcut command,e0b604b857-a941-d59d-b743-5bdf7ff707
12dcd864ae-9b44-8b81-2cde-6553a7d736|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 12dcd864）|未识别命令（ID前缀 12dcd864）,未识别快捷键命令,unknown shortcut command,12dcd864ae-9b44-8b81-2cde-6553a7d736
4ff28e56d9-fa4f-b5a3-17be-5699376026|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 4ff28e56）|未识别命令（ID前缀 4ff28e56）,未识别快捷键命令,unknown shortcut command,4ff28e56d9-fa4f-b5a3-17be-5699376026
ba01987ffe-1d4a-86bf-e4cc-197103715e|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 ba01987f）|未识别命令（ID前缀 ba01987f）,未识别快捷键命令,unknown shortcut command,ba01987ffe-1d4a-86bf-e4cc-197103715e
f52b539060-9e4d-a486-9c71-7dd86c9fbd|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 f52b5390）|未识别命令（ID前缀 f52b5390）,未识别快捷键命令,unknown shortcut command,f52b539060-9e4d-a486-9c71-7dd86c9fbd
51e8ab72f7-0440-d283-1e5d-ba63e8e6c2|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 51e8ab72）|未识别命令（ID前缀 51e8ab72）,未识别快捷键命令,unknown shortcut command,51e8ab72f7-0440-d283-1e5d-ba63e8e6c2
d5377fad92-2846-6991-fde7-98c148c9be|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 d5377fad）|未识别命令（ID前缀 d5377fad）,未识别快捷键命令,unknown shortcut command,d5377fad92-2846-6991-fde7-98c148c9be
361f71f3ff-bf4f-beba-1ec3-8b9a40553e|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 361f71f3）|未识别命令（ID前缀 361f71f3）,未识别快捷键命令,unknown shortcut command,361f71f3ff-bf4f-beba-1ec3-8b9a40553e
5fa62df440-8945-71ad-213f-93a7594035|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 5fa62df4）|未识别命令（ID前缀 5fa62df4）,未识别快捷键命令,unknown shortcut command,5fa62df440-8945-71ad-213f-93a7594035
c20943fbd8-684b-e4ac-47fa-02edcda3f4|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 c20943fb）|未识别命令（ID前缀 c20943fb）,未识别快捷键命令,unknown shortcut command,c20943fbd8-684b-e4ac-47fa-02edcda3f4
a49c4069a1-b84a-7c98-735c-fb2c78126e|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 a49c4069）|未识别命令（ID前缀 a49c4069）,未识别快捷键命令,unknown shortcut command,a49c4069a1-b84a-7c98-735c-fb2c78126e
1d6a88dc1e-2f4d-c0b8-84cc-6bac29c1ef|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 1d6a88dc）|未识别命令（ID前缀 1d6a88dc）,未识别快捷键命令,unknown shortcut command,1d6a88dc1e-2f4d-c0b8-84cc-6bac29c1ef
1d9cc79520-3f4d-3fb8-21f9-6951f6daae|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 1d9cc795）|未识别命令（ID前缀 1d9cc795）,未识别快捷键命令,unknown shortcut command,1d9cc79520-3f4d-3fb8-21f9-6951f6daae
bc6d87b787-c945-80a8-d03d-75b4bfd91a|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 bc6d87b7）|未识别命令（ID前缀 bc6d87b7）,未识别快捷键命令,unknown shortcut command,bc6d87b787-c945-80a8-d03d-75b4bfd91a
6b723ecb8c-8a4f-4491-e6d4-6b186509fe|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 6b723ecb）|未识别命令（ID前缀 6b723ecb）,未识别快捷键命令,unknown shortcut command,6b723ecb8c-8a4f-4491-e6d4-6b186509fe
6e52de66ff-6544-739f-edbf-877b68afa6|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 6e52de66）|未识别命令（ID前缀 6e52de66）,未识别快捷键命令,unknown shortcut command,6e52de66ff-6544-739f-edbf-877b68afa6
1533b7aaf9-804a-04be-1e9c-93f1f95163|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 1533b7aa）|未识别命令（ID前缀 1533b7aa）,未识别快捷键命令,unknown shortcut command,1533b7aaf9-804a-04be-1e9c-93f1f95163
9cee089e3d-9e49-50a2-27ee-d93f43a5f7|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 9cee089e）|未识别命令（ID前缀 9cee089e）,未识别快捷键命令,unknown shortcut command,9cee089e3d-9e49-50a2-27ee-d93f43a5f7
189192114a-484f-2684-875c-5ac2ba0768|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 18919211）|未识别命令（ID前缀 18919211）,未识别快捷键命令,unknown shortcut command,189192114a-484f-2684-875c-5ac2ba0768
0c5c8ed938-b944-12ad-3c6c-9e1e999c09|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 0c5c8ed9）|未识别命令（ID前缀 0c5c8ed9）,未识别快捷键命令,unknown shortcut command,0c5c8ed938-b944-12ad-3c6c-9e1e999c09
73622dabef-4240-afb0-e0e5-08f63eb394|advancedcommand|其他/待确认/未知命令|未识别命令（ID前缀 73622dab）|未识别命令（ID前缀 73622dab）,未识别快捷键命令,unknown shortcut command,73622dabef-4240-afb0-e0e5-08f63eb394
";
    }
}
