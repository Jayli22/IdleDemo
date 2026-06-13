# 全局工作规则
- 简短回答,只讲重点。
- 改代码前先查看相关文件。
- 不确定就问,不要假设。
- 改动只输出 diff,不重复贴全文。

# 代码搜索规则
- 查找符号、函数、变量时,**优先使用 ripgrep (rg)**
- 用 `rg` 搜索,不要使用 `cat` 读取大于 200 行的文件
- 查找结构化代码(如某个类的所有方法)时,使用 ast-grep
- 示例命令:
  - `rg "functionName" --type ts`
  - `ast-grep --pattern 'function $NAME() { $$ }'`
