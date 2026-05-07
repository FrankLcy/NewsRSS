import { createRouter, createWebHistory } from 'vue-router'
import WechatSourceList from '../views/WechatSourceList.vue'

export default createRouter({
  history: createWebHistory(),
  routes: [{ path: '/', component: WechatSourceList }]
})
