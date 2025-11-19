import { useState } from "react"
import API from "../../../Axios"

export const useDeleteFolder = () => {
    const [removeFolderResult,setResult] = useState(null)
    const removeFolder = async (params) => {
        try {
            const res = await API.delete(`/folder/${params}`)
            setResult(res)
            return res;
        }catch(err) {
            throw err
        }
    }

    return {removeFolder,removeFolderResult,setResult}
}