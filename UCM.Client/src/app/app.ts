import { Component, OnInit, ChangeDetectorRef } from '@angular/core'; // 1. 引入 ChangeDetectorRef
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App implements OnInit {
  private apiUrl = '/api/config';
  
  configs: any[] = [];
  currentSource = 'env';
  newKey = '';
  newValue = '';
  isLoading = false;
  // 新增：当前 JSON 路径
  jsonPath = ''; 
  isEditingPath = false; // 是否正在编辑路径
  newPathInput = '';     // 编辑框的临时变量

  // 2. 注入 ChangeDetectorRef (cdr)
  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef 
  ) {}

  ngOnInit() {
    this.loadConfigs();
  }

  getSourceName() {
    return this.currentSource === 'env' ? '系统环境变量' : '本地 JSON 文件';
  }

  switchSource(source: string) {
    if (this.currentSource === source) return;

    this.currentSource = source;
    this.newKey = '';
    this.newValue = '';
    this.configs = []; 
    
    // 如果切到了 json tab，额外加载一次路径信息
    if (source === 'json') {
      this.loadJsonPath();
    }

    this.loadConfigs();
  }

  // 新增：加载路径
  loadJsonPath() {
    this.http.get<any>(`${this.apiUrl}/json/path`)
      .subscribe({
        next: (res) => {
          this.jsonPath = res.path;
          this.newPathInput = res.path; // 初始化输入框
        }
      });
  }

  // 新增：开始编辑路径
  startEditPath() {
    this.isEditingPath = true;
  }

  // 新增：取消编辑
  cancelEditPath() {
    this.isEditingPath = false;
    this.newPathInput = this.jsonPath; // 还原
  }

  // 新增：保存新路径
  saveJsonPath() {
    if (!this.newPathInput.trim()) return;

    this.http.post(`${this.apiUrl}/json/path`, { path: this.newPathInput })
      .subscribe({
        next: () => {
          this.isEditingPath = false;
          this.jsonPath = this.newPathInput;
          this.loadConfigs(); // 路径变了，数据可能也变了，重新加载列表
          alert('路径已切换，配置将存储在新位置。');
        },
        error: (err) => alert('切换失败: ' + err.message)
      });
  }

  loadConfigs() {
    this.isLoading = true;
    
    // 3. 防缓存策略：在 URL 后面加一个随机时间戳
    // 这样浏览器每次都会觉得这是一个新请求，强制去服务器拿最新数据
    const timestamp = new Date().getTime();
    const url = `${this.apiUrl}/${this.currentSource}?t=${timestamp}`;

    this.http.get<any[]>(url)
      .subscribe({
        next: (data) => {
          console.log('数据已接收:', data); // 调试日志
          this.configs = data;
          this.isLoading = false;

          // 4. 暴力刷新：强制 Angular 检查视图更新
          // 解决“数据变了但界面没动”的问题
          this.cdr.detectChanges(); 
        },
        error: (err) => {
          console.error('加载失败', err);
          this.isLoading = false;
          this.cdr.detectChanges(); // 出错了也要刷新视图，关掉 loading
        }
      });
  }

  saveConfig() {
    if(!this.newKey.trim()) return;

    const payload = { 
      key: this.newKey.trim(), 
      value: this.newValue.trim(), 
      source: this.currentSource 
    };
    
    this.http.post(`${this.apiUrl}/${this.currentSource}`, payload)
      .subscribe({
        next: () => {
          console.log('保存成功，正在重载...');
          this.newKey = '';
          this.newValue = '';
          // 保存成功后重新加载
          this.loadConfigs();
        },
        error: (err) => alert('保存失败: ' + err.message)
      });
  }

  deleteConfig(key: string) {
    if(!confirm(`确定要从【${this.getSourceName()}】中删除 "${key}" 吗?`)) return;
    
    this.http.delete(`${this.apiUrl}/${this.currentSource}/${key}`)
      .subscribe({
        next: () => {
          console.log('删除成功，正在重载...');
          this.loadConfigs();
        },
        error: (err) => alert('删除失败: ' + err.message)
      });
  }
}